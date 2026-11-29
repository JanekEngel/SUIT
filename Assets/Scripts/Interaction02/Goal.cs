using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class Goal : MonoBehaviour
{
    
    // The mouse object which is supposed to get to the goal
    [SerializeField]
    public GameObject mouse = null;
    
    // The radius in which the goal triggers
    [SerializeField]
    public float goalRadius = 1.0f;
    
    // The win screen shown when the goal is reached (hidden by default in the scene)
    [SerializeField]
    public GameObject winScreen = null;
    
    // makes sure the goal only triggers once
    private bool _goalReached = false;
    
    void Start()
    {
        // check if mouse object was properly set
        if (this.mouse == null)
            throw new NullReferenceException("The mouse object is null.");
    }
    
    void Update()
    {
        // check if the goal was reached
        if (Vector3.Distance(this.transform.position, this.mouse.transform.position) <= this.goalRadius)
            this.OnGoal();
    }

    // confetti

    // This method is called when the goal is reached
    void OnGoal()
    {
        if (this._goalReached)
            return;
        this._goalReached = true;
        
        Debug.Log("GOAL REACHED!!!!!");
        
        // show the win screen
        if (this.winScreen != null)
            this.winScreen.SetActive(true);
    }
    
    // Called by the continue button on the win screen
    public void ContinueButtonClicked()
    {
        SceneManager.LoadScene("MainScene");
    }
    
}
