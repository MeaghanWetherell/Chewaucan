using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace QuestSystem
{
    //stores quest data prior to quest initialization
    [CreateAssetMenu]
    public class QuestObj : ScriptableObject
    {
        [Tooltip("Quest name as it should appear in the quest log")]
        public string questName;

        [Tooltip("Quest name in English")]
        public string questNameEN;

        [Tooltip("It doesn't matter what this is, as long it's not the same for any two quests. Case ignored.")] 
        public string uniqueID;

        [Tooltip("Quest type")] 
        public SaveDialProgressData.Dial type;
        
        [Tooltip("File containing a description of the quest. see example.txt for format")]
        public TextAsset descriptionFile;

        [Tooltip("File containing quest updates (appended to the default description on certain triggers)")]
        public TextAsset questUpdatesFile;

        [Tooltip("File containing the message that should appear when the player first receives the quest. Raw text, no formatting requirements")]
        public TextAsset initFile;
        
        [Tooltip("File containing the message that should appear when the player finishes the quest. Raw text, no formatting requirements")]
        public TextAsset completeFile;

        [Tooltip("The name of the objectives as it should appear with a count in the quest log. see examples")]
        public List<string> objectives;

        [Tooltip("The number of times the objective must be completed to finish the quest, each entry must correspond by index to objectives")]
        public List<float> countsRequired;

        [Tooltip("OPTIONAL Default amount of progress to add every time the objective is performed, each entry must correspond by index to objectives")]
        public List<float> countsAdded;

        [Tooltip("OPTIONAL narration to play on quest received")]
        public Narration.Narration receivedNarration;

        [Tooltip("OPTIONAL narration to play on quest complete")]
        public Narration.Narration completeNarration;

        [Tooltip("OPTIONAL ids of waypoints to unlock on completion")]
        public List<string> OnCompleteWPIDs;
        
        [Tooltip("OPTIONAL ids of waypoints to unlock on start")]
        public List<string> OnStartWPIDs;

        [Tooltip("OPTIONAL - set false to turn off quest completion popup")]
        public bool ShowCompletion = true;
        
        private void Awake()
        {
            Debug.Log("setting q name en to " + questNameEN);
            questNameEN = questName;
            LanguageManager.updateLangText += UpdateLanguage;
            UpdateLanguage();
        }

        public void UpdateLanguage()
        {
            Debug.Log("q name englishj: " + questNameEN);
            questName = LanguageManager.GetLanguageObj().GetQuestName(questNameEN);
            Debug.Log("update language on q obj: " + questName);

            if (uniqueID == "bigendless" || uniqueID == "smallendless")
            {
                descriptionFile = Resources.Load("TextFiles/"+LanguageManager.GetLanguageObj().name+"/Quest/" + "Endless Desc") as TextAsset;
                initFile = Resources.Load("TextFiles/"+LanguageManager.GetLanguageObj().name+"/Quest/" + "Endless Init") as TextAsset;
            }
            else
            {
                descriptionFile = Resources.Load("TextFiles/"+LanguageManager.GetLanguageObj().name+"/Quest/" + questNameEN + " Desc") as TextAsset;
                initFile = Resources.Load("TextFiles/"+LanguageManager.GetLanguageObj().name+"/Quest/" + questNameEN + " Init") as TextAsset;
            }
            questUpdatesFile = Resources.Load("TextFiles/"+LanguageManager.GetLanguageObj().name+"/Quest/" + questNameEN + " Update") as TextAsset;
            completeFile = Resources.Load("TextFiles/"+LanguageManager.GetLanguageObj().name+"/Quest/" + questNameEN + " Comp") as TextAsset;
        }
        
    }
    
    
}