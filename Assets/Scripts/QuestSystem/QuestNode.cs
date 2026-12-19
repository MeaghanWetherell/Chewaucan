using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using LoadGUIFolder;
using Misc;
using UnityEngine;
using UnityEngine.Events;

namespace QuestSystem
{
    //object storing data about a particular quest
    [Serializable]
    public class QuestNode : IComparable<QuestNode>
    {
        //Name of the associated quest object
        public string QObjName;
        
        //initialization narration
        [NonSerialized]public Narration.Narration startNarration;
        
        //completion narration
        [NonSerialized]public Narration.Narration completionNarration;
        
        //name of the quest in english, used as an identifier, should ensure unique names
        [NonSerialized]public string questNameEN;
        
        //name of the quest is it should appear in game
        [NonSerialized]public string name;

        //unique id of the quest
        [NonSerialized]public string id;

        //short description of the quest
        [NonSerialized]public string shortDescription;

        //long description of the quest
        [NonSerialized]public string longDescription;
        
        //title for each update
        [NonSerialized]public List<string> qUpdateTitles;
        //title for each update translated
        [NonSerialized]public List<string> qUpdateTitlesTR;
        
        //quest updates
        [NonSerialized]public List<string> qUpdates;
        //quest updates translated
        [NonSerialized]public List<string> qUpdatesTR;

        //the unlock status of each of this quest's updates, mapped by index
        public List<bool> updateUnlocks;

        //completion text
        [NonSerialized]public string compText;

        //Whether the completion text popup should show
        [NonSerialized] public bool ShowCompletion = true;

        //list of the objectives to be completed
        [NonSerialized]public List<string> objectives;

        //list of the required count per objective mapped by index
        [NonSerialized]public List<float> requiredCounts;

        //current count per objective mapped by index
        public List<float> counts = new List<float>();

        //default count increment for each objective, mapped by index.
        //initialized to 1 if a value is not received
        [NonSerialized]public List<float> countsPerAction;

        //quest type: Archaeology, Biology, or Geology
        [NonSerialized]public SaveDialProgressData.Dial type;

        [NonSerialized]public UnityEvent<string> OnComplete = new UnityEvent<string>();

        [NonSerialized]public List<string> WPUnlockIDs = new List<string>();

        public bool isComplete = false;

        public bool isPinned = false;

        public static GameObject qUpdatePopUp;

        public bool isMainQuest = false;

        [NonSerialized]private QuestObj questData;

        private void Awake()
        {
            Debug.Log("adding quest node update language");
            LanguageManager.updateQuestNode += UpdateLanguage;
        }
        public void UpdateLanguage()
        {
            Debug.Log("update language on quest node");
            questData = Resources.Load<QuestObj>("QObjects/"+QObjName);
            questData.UpdateLanguage();
            
            if (questData != null)
            {
                name = questData.questName;
                ReadDescriptionFile(questData.descriptionFile);
                (qUpdatesTR, qUpdateTitlesTR) = ReadUpdatesFile(questData.questUpdatesFile);
                if(questData.completeFile != null)
                    compText = questData.completeFile.ToString();
                else
                {
                    compText = "";
                }
            }
        }


        //adds the passed count to the count for the objective at index
        //returns true if the quest is complete, false otherwise
        public bool AddCount(int index, float toAdd = 0.0f)
        {
            if (isComplete)
            {
                return true;
            }

            if (toAdd == 0)
            {
                toAdd = countsPerAction[index];
            }

            counts[index] += toAdd;
            if (counts[index] >= requiredCounts[index])
            {
                counts[index] = requiredCounts[index];
                for (int i = 0; i < requiredCounts.Count; i++)
                {
                    if (counts[i] < requiredCounts[i] )
                    {
                        if(HUDManager.hudManager != null)
                            HUDManager.hudManager.ResetPins();
                        return false;
                    }
                    
                }

                isComplete = true;
                if (isPinned)
                {
                    isPinned = false;
                    QuestManager.questManager.ReportCompletion(this, true);
                }
                else
                {
                    QuestManager.questManager.ReportCompletion(this);
                }
                OnComplete.Invoke(id);
                return true;
            }

            if (isPinned)
            {
                HUDManager.hudManager.ResetPins();
            }

            return false;
        }
        
        //Create a popup for a quest update
        private void CreateUpdatePopUP(int index)
        {
            if (qUpdatePopUp == null)
                qUpdatePopUp = Resources.Load<GameObject>("QuestUpdatePopUp");
            LoadGUIManager.loadGUIManager.InstantiatePopUp(qUpdatePopUp, qUpdateTitlesTR[index], qUpdatesTR[index], null, true);
        }
        
        //Unlocks the update with the passed title
        public bool UnlockUpdate(string title, bool createPopUp = true)
        {
            for (int i = 0; i < qUpdateTitles.Count; i++)
            {
                if (qUpdateTitles[i].Trim().Equals(title))
                {
                    return UnlockUpdate(i, createPopUp);
                }
            }
            return false;
        }
        
        //get whether the update with the passed title has been unlocked
        public bool isUpdateUnlocked(string title)
        {
            for (int i = 0; i < qUpdateTitles.Count; i++)
            {
                if (qUpdateTitles[i].Trim().Equals(title))
                {
                    return updateUnlocks[i];
                }
            }
            return false;
        }

        //Unlocks the update at the passed position in the order
        public bool UnlockUpdate(int updateNum, bool createPopUp = true)
        {
            if (updateNum < 0)
            {
                return UnlockUpdate();
            }
            if (updateNum >= updateUnlocks.Count)
            {
                Debug.Log("Got invalid unlock number");
                return false;
            }
            if(!updateUnlocks[updateNum] && createPopUp)
                CreateUpdatePopUP(updateNum);
            updateUnlocks[updateNum] = true;
            return true;
        }
        
        //get whether the update at the passed index has been unlocked
        public bool isUpdateUnlocked(int updateNum)
        {
            if (updateNum < 0)
            {
                return false;
            }
            if (updateNum >= updateUnlocks.Count)
            {
                Debug.Log("Got invalid unlock number");
                return false;
            }
            return updateUnlocks[updateNum];
        }
        
        //Unlocks the next locked update
        public bool UnlockUpdate()
        {
            for (int i = 0; i < updateUnlocks.Count; i++)
            {
                if (!updateUnlocks[i])
                {
                    CreateUpdatePopUP(i);
                    updateUnlocks[i] = true;
                    return true;
                }
            }
            return false;
        }

        //builds a quest node from the passed data object
        //registers itself with the quest manager
        //warning: the quest manager will not accept nodes with duplicate ids, therefore,
        //use QuestManager.questManager.getNode([name]) to save references to node objects, 
        //even when you instantiate one
        public QuestNode(QuestObj data)
        {
            LanguageManager.updateQuestNode += UpdateLanguage;
            questData = data;
            QObjName = data.name;
            name = data.questName;
            questNameEN = data.questNameEN;
            updateUnlocks = new List<bool>();
            InitDVs(data);
            foreach (string wp in data.OnStartWPIDs)
            {
                WPUnlockSerializer.wpUnlockSerializer.Unlock(wp);
            }
            if (!QuestManager.questManager.RegisterNode(this))
            {
                return;
            }
        }

        //initialize all fields that come from the QObj
        private void InitDVs(QuestObj data)
        {
            name = data.questName;
            questNameEN = data.questNameEN;
            id = data.uniqueID.ToLower();
            type = data.type;
            objectives = data.objectives;

            if (data.descriptionFile != null)
            {
                ReadDescriptionFile(data.descriptionFile);
            }
            
            TextAsset updatesFile = Resources.Load("TextFiles/EN/Quest/" + questNameEN + " Update") as TextAsset;
            if (updatesFile != null)
            {
                (qUpdates, qUpdateTitles) = ReadUpdatesFile(updatesFile);
                (qUpdatesTR, qUpdateTitlesTR) = ReadUpdatesFile(data.questUpdatesFile);
                
                if (qUpdateTitles != null)
                {
                    while (updateUnlocks.Count < qUpdateTitles.Count)
                    {
                        updateUnlocks.Add(false);
                    }
                }
            }

            if(data.completeFile != null)
                compText = data.completeFile.ToString();
            else
            {
                compText = "";
            }

            ShowCompletion = data.ShowCompletion;

            requiredCounts = data.countsRequired;
            
            if (requiredCounts == null)
            {
                requiredCounts = new List<float>();
            }
            while (requiredCounts.Count < objectives.Count)
            {
                requiredCounts.Add(1);
            }
            countsPerAction = data.countsAdded;
            if (countsPerAction == null)
            {
                countsPerAction = new List<float>();
            }
            while (countsPerAction.Count < requiredCounts.Count)
            {
                countsPerAction.Add(1);
            }
            while (counts.Count < requiredCounts.Count)
            {
                counts.Add(0);
            }
            startNarration = data.receivedNarration;
            completionNarration = data.completeNarration;
            List<string> ids = data.OnCompleteWPIDs;
            WPUnlockIDs = new List<string>();
            while (WPUnlockIDs.Count < ids.Count)
            {
                WPUnlockIDs.Add(ids[WPUnlockIDs.Count]);
            }
        }

        public void callOnceInitialized()
        {
            Debug.Log("call once initialized, subscribing to updatequestnode");
            LanguageManager.updateQuestNode += UpdateLanguage;
            OnComplete = new UnityEvent<string>();
            QuestObj data = Resources.Load<QuestObj>("QObjects/"+QObjName);
            data.UpdateLanguage();
            questData = data;
            InitDVs(data);
            QuestManager.questManager.RegisterNode(this);
        }

        //change the pinned status of this node
        public void ChangePinned()
        {
            isPinned = !isPinned;
            if (isPinned)
            {
                QuestManager.questManager.AddPin(this);
            }
            else
            {
                QuestManager.questManager.RemovePin(this);
            }
        }

        //read text asset into a string[]
        private string[] FileToStringArr(TextAsset file)
        {
            string fileText = file.ToString();
            string[] fileSplit = fileText.Split('\n');
            for (int i = 0; i < fileSplit.Length; i++)
            {
                fileSplit[i] = fileSplit[i].Trim(new Char[] {'\r'});
            }

            return fileSplit;
        }
        
        //reads in quest updates
        private (List<string>, List<string>) ReadUpdatesFile(TextAsset file)
        {
            List<string> updates = new List<string>();
            List<string> updateTitles = new List<string>();
            if (file == null) return (null, null);
            string[] fileSplit = FileToStringArr(file);
            string updateTitle = "";
            string update = "";
            bool titling = true;
            for (int i = 0; i < fileSplit.Length; i++)
            {
                if (fileSplit[i].Equals(""))
                    continue;
                if (fileSplit[i].Equals("--break--"))
                {
                    updates.Add(update);
                    updateTitles.Add(updateTitle);
                    update = "";
                    updateTitle = "";
                    titling = true;
                }
                else if(fileSplit[i].Equals("--title--"))
                {
                    titling = false;
                }
                else if (fileSplit[i][0] != '#')
                {
                    if (titling)
                    {
                        updateTitle += fileSplit[i]+"\n";
                    }
                    else
                    {
                        update += fileSplit[i] + "\n";
                    }
                }
            }
            if (updateTitle != "")
            {
                updateTitles.Add(updateTitle);
                updates.Add(update);
            }

            return (updates, updateTitles);
        }

        //reads in description data from text file
        private void ReadDescriptionFile(TextAsset file)
        {
            string[] fileSplit = FileToStringArr(file);
            string desc = "";
            for (int i = 0; i < fileSplit.Length; i++)
            {
                if (fileSplit[i].Equals("--break--"))
                {
                    shortDescription = desc;
                    desc = "";
                    for (int j = i + 1; j < fileSplit.Length; j++)
                    {
                        if (fileSplit[j][0] != '#')
                        {
                            desc += fileSplit[j] + "\n";
                        }
                    }
                    longDescription = desc;
                    return;
                }
                if (fileSplit[i][0] != '#')
                {
                    desc += fileSplit[i] + "\n";
                }
            }
            shortDescription = desc;
            longDescription = "";
        }
        
        //order quest nodes
        //pinned->unpinned->complete
        //for two nodes in the same category, returns alphabetical based on string compare
        //use of string compare is a possible issue if game is made multi-language.
        public int CompareTo(QuestNode other)
        {
            if (questNameEN.Equals(other.questNameEN))
            {
                return 0;
            }
            if (isMainQuest && !other.isMainQuest)
            {
                return -1;
            }
            if (isPinned && !other.isPinned)
            {
                return -1;
            }
            if (other.isPinned && !isPinned)
            {
                return 1;
            }
            if (!isComplete && other.isComplete)
            {
                return -1;
            }
            if (!other.isComplete && isComplete)
            {
                return 1;
            }
            return String.Compare(questNameEN, other.questNameEN);
        }
        
    }
}