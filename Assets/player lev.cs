using UnityEngine;

public class playerlev : MonoBehaviour
{
    public float velocidade = 5f;

    public Animator anim;

    int andandoHash;


    void Start()
    {
        andandoHash = Animator.StringToHash("andando");
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movimento = new Vector3(horizontal, 0, vertical);

        transform.Translate(movimento * velocidade * Time.deltaTime, Space.World);

        {
            if (movimento != Vector3.zero)
            {
                transform.forward = movimento;
            }

            bool andando = movimento.magnitude > 0;
            anim.SetBool(andandoHash, andando);
            if (Input.GetKey(KeyCode.W))
            {
                transform.Translate(0, 0, velocidade * Time.deltaTime, Space.World);
                andando = true;
            }

            if (Input.GetKey(KeyCode.S))
            {
                transform.Translate(0, 0, -velocidade * Time.deltaTime, Space.World);
                andando = true;
            }

            if (Input.GetKey(KeyCode.A))
            {
                transform.Translate(-velocidade * Time.deltaTime, 0, 0, Space.World);
                andando = true;
            }

            if (Input.GetKey(KeyCode.D))
            {
                transform.Translate(velocidade * Time.deltaTime, 0, 0, Space.World);
                andando = true;
            }
        }
    }
}
