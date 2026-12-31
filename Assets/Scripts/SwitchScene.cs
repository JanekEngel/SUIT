using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchScene : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.touches[0].position);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform.tag == "Object")
                {
                    SceneManager.LoadScene("Interaction01");
                }
                if (hit.transform.tag == "Player")
                {
                    SceneManager.LoadScene("Interaction02");
                }
            }
        }
    }
}
