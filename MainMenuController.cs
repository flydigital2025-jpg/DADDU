using UnityEngine;
using UnityEngine.SceneManagement;
// Click anywhere or press Space to start the RaceScene
public class MainMenuController : MonoBehaviour {
    void OnGUI(){
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 28;
        style.alignment = TextAnchor.MiddleCenter;
        Rect r = new Rect(0, Screen.height*0.2f, Screen.width, 50);
        GUI.Label(r, "HORSE RUSH", style);
        Rect r2 = new Rect(Screen.width*0.3f, Screen.height*0.45f, Screen.width*0.4f, 60);
        if(GUI.Button(r2, "PLAY (Click or press Space)")){
            StartRace();
        }
        Rect r3 = new Rect(0, Screen.height*0.9f, Screen.width, 30);
        GUI.Label(r3, "Click anywhere or press Space to Play", GUI.skin.label);
    }
    void Update(){
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)){
            StartRace();
        }
    }
    void StartRace(){
        SceneManager.LoadScene("RaceScene");
    }
}
