using UnityEngine;
using System.Collections;
public class RaceManager : MonoBehaviour {
    public float raceDuration = 30f;
    float timer = 0f;
    bool running = false;
    GameObject horse;
    void Start(){
        // Spawn a simple horse actor
        horse = new GameObject("Horse");
        horse.transform.position = Vector3.zero;
        horse.AddComponent<HorseController>();
        // visual placeholder: add a cube
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.parent = horse.transform;
        cube.transform.localPosition = Vector3.zero;
        cube.transform.localScale = new Vector3(1f,0.6f,2f);
        running = true;
    }
    void Update(){
        if(!running) return;
        timer += Time.deltaTime;
        if(timer >= raceDuration){
            running = false;
            Debug.Log("Race finished. Time: " + timer);
            // show simple result by loading MainMenu after short delay
            StartCoroutine(EndRoutine());
        }
    }
    IEnumerator EndRoutine(){
        yield return new WaitForSeconds(2f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    void OnGUI(){
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 18;
        Rect r = new Rect(10,10,200,30);
        GUI.Label(r, "Timer: " + Mathf.Clamp((int)(raceDuration - timer),0,999).ToString(), style);
        if(horse != null){
            var hc = horse.GetComponent<HorseController>();
            if(hc != null){
                Rect r2 = new Rect(10,40,200,30);
                GUI.Label(r2, "Speed: " + hc.currentSpeed.ToString("F1"), style);
            }
        }
    }
}
