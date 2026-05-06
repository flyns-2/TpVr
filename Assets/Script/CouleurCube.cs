using UnityEngine;

public class CouleurCube : MonoBehaviour
{
    public int indiceCouleur;
    private ColorGameManager manager;

    void Start()
    {
        manager = Object.FindAnyObjectByType<ColorGameManager>();
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
               

                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                   

                    if (hit.transform == transform)
                    {
                        
                        manager.Reponse(indiceCouleur);
                    }
                }
            }
        }
    }
}