
using UnityEngine;
using System.Collections;

public class ColorGameManager : MonoBehaviour
{

    public Renderer mainCubeCouleur;
    public TMPro.TextMeshProUGUI scoreText;
    public Material[] couleurs;
    public GameObject[] couleursCubes;
    public int score = 0;

    private int index = -1;
    private bool click = false;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(GameLoop());

    }

    IEnumerator GameLoop()
    {
        while (true)// boucle de gameplay
        {
            yield return new WaitForSeconds(5f); // Gestion du timer 

            index = Random.Range(0, couleurs.Length);
            mainCubeCouleur.material = couleurs[index];
            click = true;

            yield return new WaitForSeconds(3f);
            click = false;
        }
    }



    public void Reponse(int indice)
    {
        if (!click) return;

        if (indice == index)
        {
            score++;
     
        }
        else
        {
            score--;
            if (score < 0) score = 0;
            
        }

        scoreText.text = "Score : " + score;
        click = false;
    }

}
