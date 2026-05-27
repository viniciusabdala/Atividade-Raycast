using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Analytics.IAnalytic;

public class Movimentacao : MonoBehaviour
{

    public float speed = 5f;
    public float mouseSensitivity = 200f;
    Color color;
    Ray ray;
    Vector3 point;
    RaycastHit hitData;
    public int bolas1 = 0;
    public int bolas2 = 0;
    public int bolas3 = 0;
    public new Camera camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //camera = GetComponent<Camera>();  
    }

    // Update is called once per frame
    void Update()
    {
        if (UnityEngine.Input.GetKey(KeyCode.B))
        {
            point = new Vector3(camera.pixelWidth / 2, camera.pixelHeight / 2, 0);
            ray = camera.ScreenPointToRay(point);
            Lancar2(ray, Color.purple, 3);
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        transform.position += move * speed * Time.deltaTime;

        float mouseX = Input.GetAxis("Mouse X");
        transform.Rotate(Vector3.up * mouseX * mouseSensitivity * Time.deltaTime);

        if (Input.GetKey(KeyCode.Space))
        {
            ray = new Ray(transform.position, transform.forward);
            color = Color.yellow;
            Lancar1(ray, color, 2);
        }

        if (Input.GetKey(KeyCode.Mouse0))
        {

            ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            color = Color.green;
            Lancar3(ray, color, 1);
        }
    }

    private void Lancar1(Ray ray, Color color, int tipo)
    {
        if (Physics.Raycast(ray, out hitData))
        {
            Vector3 hitPosition = hitData.point;

            float hitDistance = hitData.distance;
            string tag = hitData.collider.tag;
            Debug.DrawRay(ray.origin, hitPosition * hitDistance, color);

            if (tag == "botao" && bolas1 < 30)
                Instantiate(Resources.Load("Prefabs/bola1", typeof(GameObject)) as GameObject, new Vector3 (0, 5f, 0), Quaternion.identity);
                //bolas1++;
                Debug.Log(bolas1);
        }
    }

    private void Lancar2(Ray ray, Color color, int tipo)
    {
        if (Physics.Raycast(ray, out hitData))
        {
            Vector3 hitPosition = hitData.point;

            float hitDistance = hitData.distance;
            string tag = hitData.collider.tag;
            Debug.DrawRay(ray.origin, hitPosition * hitDistance, color);

            if (tag == "botao" && bolas2 < 30)
                Instantiate(Resources.Load("Prefabs/bola2", typeof(GameObject)) as GameObject, new Vector3(0, 5f, 0), Quaternion.identity);
            //bolas2++;
            Debug.Log(bolas2);
        }
    }

    private void Lancar3(Ray ray, Color color, int tipo)
    {
        if (Physics.Raycast(ray, out hitData))
        {
            Vector3 hitPosition = hitData.point;

            float hitDistance = hitData.distance;
            string tag = hitData.collider.tag;
            Debug.DrawRay(ray.origin, hitPosition * hitDistance, color);

            if (tag == "bola")
            {
                Destroy(hitData.collider.gameObject);
            }
                
        }
    }
    /*
    private void destruirBola()
    {
        destruirBola(bolas);
    }

    private void destruirBola(GameObject[] bolas)
    {
        GameObject[] bolas = GameObject.FindGameObjectWithTag("bola");
        Destroy(bolas);

        foreach (GameObject obj in bolas)
        {
            Destroy(obj);
        }
    }
    */
}
