using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using Unity.VisualScripting;
using UnityEngine;

namespace Language
{
    [CreateAssetMenu(menuName = "Language/LanguageObject")]
    //scriptable object to store all text data for each language.
    public class LanguageObject : ScriptableObject
    {
        [Tooltip("Language name")] public string langName;

        [Header("Main Menu Buttons")] public static string continueBtn;
        public static string continueWith;
        public static string load;
        public static string newGame;
        public static string loadGame;
        public static string options;
        public static string credits;
        public static string help;
        public static string quit;
        public static string paused;
        public static string resume;
        public static string mainMenu;
        

        public string[] mainMenuButtonArray =
            { continueBtn, continueWith, load, newGame, loadGame, options, credits, help, quit, paused , resume, mainMenu};

        [Header("Options Menu Buttons")] public static string graphics;
        public static string controls;
        public static string audio;
        public static string language;
        public static string back;
        public string[] optionsMenuButtonArray = { graphics, controls, audio, language, back };

        [Header("Graphics Menu Text")] public static string fullScreen;
        public static string quality;
        public static string vSync;
        public static string resolution;
        public static string cameraSensitivity;
        public static string applyChanges;
        public string[] graphicsMenuText = { fullScreen, quality, vSync, resolution, cameraSensitivity, applyChanges };

        [Header("Dropdown Buttons")] public static string veryLow;
        public static string low;
        public static string medium;
        public static string high;
        public static string veryHigh;
        public static string ultra;
        public string[] dropdownButtons = { veryLow, low, medium, high, veryHigh, ultra };

        [Header("Dropdown Languages")] public static string english;
        public static string french;
        public string[] dropdownLanguages = { english, french };

        [Header("Controls Menu Text")] public static string moveForward;
        public static string moveBackward;
        public static string strafeLeft;
        public static string strafeRight;
        public static string jump;
        public static string questMenu;
        public static string hideMap;
        public static string astrolabe;
        public static string turnRight;
        public static string turnLeft;
        public static string sprint;
        public static string openMap;
        public static string interact;
        public static string skip;
        public static string flipBone;
        public static string openBoneUI;
        public static string stopClimbing;
        public static string endGame;
        public static string resetToDefaults;

        public string[] controlsMenuText =
        {
            moveForward, moveBackward, strafeLeft, strafeRight, jump, questMenu, hideMap, astrolabe,
            turnRight, turnLeft, sprint, openMap, interact, skip, flipBone, openBoneUI, stopClimbing, endGame,
            resetToDefaults
        };

        [Header("Audio Menu Text")] public static string master;
        public static string sfx;
        public static string dialogue;
        public static string music;
        public static string subtitles;
        public string[] audioMenuText = { master, sfx, dialogue, music, subtitles };

        [Header("Help Menu Text")] public static string backToMainMenu;
        public static string backToHelpMenu;

        //What am I supposed to do?
        public static string question1;

        //How do I fast travel and teleport?
        public static string question2;

        //How do I get rid of these flies?
        public static string question3;

        //Help, my astrolabe won't work!
        public static string question4;

        public string[] helpMenuText = { question1, question2, question3, question4, backToMainMenu, backToHelpMenu };

        [Header("Match 3 Level Select")]
        public string level; //Level
        public static string levels; //Levels
        public static string boneCatalogue; //The Bone Catalogue
        public string[] levelSelectText = {levels, boneCatalogue };
        
        [Header("Match 3")]
        public string lose; //You Lose!
        public string retry; //Retry
        public string score; //Score
        public string playAgain; //Play Again!
        public string win; //You Win!
        public string nextLevel; //Next Level
        public string noMatches; //No matches remaining!
        public string scoreReached; //You reached the required score!
        public string timeUp; //Time up!
        public string time; //Time: 
        public string timeRemaining; //Time Remaining: 
        public string outOf; //out of
        public string highScore; //High Score
        public string highScores; //High Scores
        public string endless; //Endless
        public string objective; //Objective:
        
        public static string boneView; //Bone View

        public string[] match3Text = { boneView };

        [Header("Match 3 Rules")]
        public string swapBones; //Swap bones to identify them by making #threeOrMore matches in a row
        public string threeOrMore; //3 or more
        public string matchBones; //Match bones by #type
        public string dragBones; //#rightClickDrag to move bone
        public string viewBones; //To view, #rightClick
        public string anatomy;
        public string species;
        public string anatomySpecies; //anatomy and species
        public string rightClick;
        public string rightClickDrag; //Right click and drag

        [Header("Match 3 Objectives")]
        public string endlessObjective; //Play endlessly for fun!
        public string femursObjective; //Match femurs to identify your fossil.
        public string vertObjective; //Match vertebrae to find clues about the past.
        public string bonesObjective; //Match bones within a species to uncover clues. 

        [Header("Match 3 Help")]
        public string matchIdentical; //match identical bones!
        public string matchType; //match bones of the same type (e.g. skull to skull, femur to femur)
        public string matchSpecies; //match bones from the same species!
        public string currently;
        public string panCamera; //pan the secondary camera

        [Header("Plateau Minigame")]
        public string platLose; //You didn't get the right date in time!
        public string badDateCarbonate; //Bad date! This rock is carbonate!
        public string badDateLevel; //Bad date! This tufa is from the wrong level!
        public string yearsAgo; //Years Ago!
        public string rattlesnake; //You were bitten by a rattlesnake! Watch out!
        public string tumbleweed; //You got hit by a tumbleweed! Watch out!
        public string winMessage; //You got the right date!
        
        public static string ageConfidence; //Age Confidence:
        public static string timeRemainingP; //Time Remaining:
        public static string letsPlay; //Let's Play!
        public static string plateauDatingGame; //Plateau Dating Game
        public string[] plataeuText = {ageConfidence, timeRemainingP, letsPlay, plateauDatingGame};
        

        [Header("Popups")]
        public string deerFliesTitle; //Deer Flies!
        public string deerFliesMsg; //You've been swarmed by deer flies!
        public string backToPresent; //Back to the Present!
        public string returnToPresentMsg; //Press #key to open your astrolabe and return to the present!
        public string returnToPresentMsg2; //Open your astrolabe and return to the present!
        public string tutorialDone; //The tutorial is done!
        public string tutorialDoneMsg; //You can now explore the map for more clues. Press #questKey to see your progress. Press #mapKey to open the map and fast travel. When you're ready to tell your story, press #endKey to end the game.
        public string movement; //Movement
        public string movementMsg; //Use WASD to move
        public string theBonePile; //The Bone Pile
        public string theBonePileMsg; //Interact with bones with Tab. Find the bone that matches yours!
        public string openAstrolabe; //Open the Astrolabe!
        public string openAstrolabeMsg; //Press #key to open the astrolabe.
        
        [Header("Create Save")]

        [Tooltip("Slot number should be written as #slot and existing name should be #name")]
        //"Enter name for save in slot #slot or leave blank to use existing name #name"
        public string enterSaveName;

        //"Enter save name..."
        public string enterSaveNamePlaceholder;

        //"File name cannot be reserved name #name"
        [Tooltip("Reserved name should be #name")]
        public string fileNameInvalidReserved;

        //"File name cannot end with ."
        public string fileNameInvalidEnd;

        //"A save with that name exists in a different slot!"
        public string fileNameInvalidExists;

        [Header("Saves menu")]
        public static string deleteSave; //Are you sure you would like to delete this save file and start a new game?
        public static string submit;
        public static string cancel;
        public static string yes;
        public static string no;
        public string[] savesMenuText = {deleteSave, submit, cancel, yes, no};

        [Header("Narration Journal")]
        public static string narrationJournal;
        public string[] narrJournalText = {narrationJournal};

        [Header("Map Text")]
        public string modernMap;
        public string pleistoceneMap;

        //Press Escape or #openmap to close
        public string mapControls1;
        //scroll to zoom
        public string mapControls2;
        //Switch map view
        public static string switchMapView;
        public static string teleport;
        
        public string[] mapMenuText = {switchMapView, teleport};

        [Header("Popups")]
        public static string endGameQ; //End Game?
        public static string confirmEnd; //Are you sure you are ready to end the case and finish the game?
        public static string decline;
        public static string confirm;
        public static string okay;
        public static string endCase; //End the case and go to the party!
        
        public string[] popUpText = {endGameQ, confirmEnd, decline, confirm, okay, endCase};

        [Header("Misc")]
        public string interactMsg; //Press #key to interact

        

        //waypoints
        public static string smallLake;
        public static string bonePile;
        public static string strangePlateaus;
        public static string caveSite;
        public static string thePast;
        public static string ancientLake;
        public static string pikaTerritory;
        public static string mammothFootprints;
        public static string tuiChub;

        public string[] waypoints =
        {
            smallLake, bonePile, strangePlateaus, caveSite, thePast, ancientLake, pikaTerritory, mammothFootprints,
            tuiChub
        };
    
        [Header("Bone Names")]
        public static string antFemur; //Antelope Femur
        public static string antHum; //Antelope Humerus
        public static string antRad; //Antelope Radius
        public static string antToe; //Antelope Toe
        public static string antUlna; //Antelope Ulna
        public static string antVert; //Antelope Vertebrae
        public static string cowCal; //Cow Calcaneum
        public static string cowFemur; //Cow Femur
        public static string cowHum; //Cow Humerus
        public static string cowTalus; //Cow Talus
        public static string cowTibia; //Cow Tibia
        public static string horseHum; //Horse Humerus
        public static string horseFemur; //Horse Femur
        public static string jackrabbitFemur; //Jackrabbit Femur
        public static string jackrabbitHum; //Jackrabbit Humerus
        public static string jackrabbitSkull; //Jackrabbit Skull
        public static string jackrabbitVert; //Jackrabbit Vertebrae
        public static string mammothVert; //Mammoth Vertebrae
        public static string marmotFemur; //Marmot Femur
        public static string marmotHum; //Marmot Humerus
        public static string marmotSkull; //Marmot Skull
        public static string mastodonFemur; //Mastodon Femur
        public static string pikaFemur; //Pika Femur
        public static string pikaHum; //Pika Humerus
        public static string pikaSkull; //Pika Skull
        public static string salmonidVert; //Salmonid Vertebrae
        public static string slothFemur; //Giant Ground Sloth Femur
        public static string chubVert; //Tui Chub Vertebrae

        public string[] boneNamesArr =
        {
            antFemur, antHum, antRad, antToe, antUlna, antVert, cowCal, 
            cowFemur, cowHum, cowTalus, cowTibia, horseHum, horseFemur, jackrabbitFemur, jackrabbitHum, 
            jackrabbitSkull, jackrabbitVert, mammothVert, marmotFemur, marmotHum, marmotSkull,
            mastodonFemur, pikaFemur, pikaHum, pikaSkull, salmonidVert, slothFemur, chubVert
        };

        [Header("Quests")]
        public static string bigSkullQ; //Big Skulls Endless
        public static string bonePileQ; //Bone Pile Quest
        public static string mainQ; //Main Quest
        public static string matchDemoQ; //Match 3 Demo Quest
        public static string sifterQ1; //Sifter Quest 1
        public static string sifterQ2; //Sifter Quest 2
        public static string sifterQ3; //Sifter Quest 3
        public static string natureLogQ; //Nature Log
        public static string platQ; //Plateau Quest
        public static string sceinceLogQ; //Science Log
        public static string smallSkullQ; //Small Skulls Endless
        public string[] questNamesArr = {bigSkullQ, bonePileQ, mainQ, matchDemoQ, sifterQ1, sifterQ2, sifterQ3, natureLogQ, platQ, sceinceLogQ, smallSkullQ};

        public static string pin; //Pin: 
        public string[] questMenuText = { pin };

        public TextAsset GetSubtitles(string narrName)
        {
            return Resources.Load<TextAsset>("TextFiles/"+LanguageManager.GetLanguageObj().name+"/Subtitles/"+narrName);
        }

        public string GetSaveHeaderText(int slot, string saveName)
        {
            enterSaveName = enterSaveName.Replace("#slot", slot.ToString());
            enterSaveName = enterSaveName.Replace("#name", saveName);
            return enterSaveName;
        }

        public string GetFileNameInvalidReserved(string inText)
        {
            fileNameInvalidReserved = fileNameInvalidReserved.Replace("#name", inText);
            return fileNameInvalidReserved;
        }

        public string GetMapControls(string inText)
        {
            mapControls1 = mapControls1.Replace("#openmap", inText);
            return mapControls1 + "\n" + mapControls2;
        }
        
        public string GetInteractMsg(string inText)
        {
            interactMsg = interactMsg.Replace("#key", inText);
            return interactMsg;
        }

        //0 = anatomy, 1 = species, 2 = both
        public string GetMatch3Rules(int type)
        {
            string rules = "";
            rules += swapBones.Replace("#threeOrMore", "\n<style=\"M3\">" + threeOrMore + "</style>\n");
            rules += "\n";
            string typeString = "";
            switch (type)
            {
                case 0:
                    typeString = anatomy;
                    break;
                case 1:
                    typeString = species;
                    break;
                case 2:
                    typeString = anatomySpecies;
                    break;
            }
            rules += matchBones.Replace("#type", "\n<style=\"M3\">" + typeString + "</style>\n");
            rules += "\n";
            rules += dragBones.Replace("#rightClickDrag", "\n<style=\"M3\">" + rightClickDrag + "</style>\n");
            rules += "\n";
            rules += viewBones.Replace("#rightClick", "\n<style=\"M3\">" + rightClick + "</style>\n");
            return rules;
        }

        public string GetBoneName(string bone)
        {
            for (int i = 0; i < boneNamesArr.Length; i++)
            {
                if (bone == LanguageManager.GetEnglishObj().boneNamesArr[i])
                {
                    return boneNamesArr[i];
                }
            }

            return null;

        }
        
        public string GetQuestName(string quest)
        {
            for (int i = 0; i < questNamesArr.Length; i++)
            {
                if (quest.Equals(LanguageManager.GetEnglishObj().questNamesArr[i]))
                {
                    Debug.Log("found name");
                    return questNamesArr[i];
                }
            }

            return null;

        }

        public string GetReturnToPresentMsg(string timeKey)
        {
            returnToPresentMsg = returnToPresentMsg.Replace("#key", timeKey);
            return returnToPresentMsg;
        }
        
        public string GetOpenAstrolabeMsg(string key)
        {
            openAstrolabeMsg = openAstrolabeMsg.Replace("#key", key);
            return openAstrolabeMsg;
        }
        
        
        
        public string GetTutorialDoneMsg(string questKey, string mapKey, string endKey)
        {
            tutorialDoneMsg = tutorialDoneMsg.Replace("#questKey", questKey);
            tutorialDoneMsg = tutorialDoneMsg.Replace("#mapKey", mapKey);
            tutorialDoneMsg = tutorialDoneMsg.Replace("#endKey", endKey);
            return tutorialDoneMsg;
        }
    }
}