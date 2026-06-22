using UnityEngine;


public class Teste_de_Sistema : MonoBehaviour
{
    private float velocidade = 5f;
    private bool podeSeMover = true;
    private float tempoSobrevivido = 0f;
    private Vector3 posJogador = Vector3.zero;
    private Vector3 posInimigo = new Vector3(5f, 0f, 0f);
    private float direcao = 0f;
    private float multiplicadorTempo = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Atividade 1
        transform.position = new Vector3(0, 5, 0);

        //Atividade 2
        transform.localScale = new Vector3(2, 2, 2);

        //Atividae 3
        transform.position += Vector3.up * 3f;

        //Atividade 5
        float distancia = Vector3.Distance(posJogador, posInimigo);
        Debug.Log("Distância calculada até o alvo: " + distancia);

    }

    // Update is called once per frame
    void Update()
    {
        //Atividade 4
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.position = Vector3.zero;
        }

        //Atividade 6 e 7
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        //Atividade 8
        if (Input.GetKeyDown(KeyCode.Space))
        {
            transform.Translate(Vector3.up);
        }

        //Atividade 9
        if (Input.GetKeyDown(KeyCode.F))
        {
            podeSeMover = false;
        }

        //Atividade 10, 11 e 12
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
        Vector3 direcao = new Vector3(horizontal, 0, vertical);
        float multiplicadorTempo = 1f;
        transform.Translate(direcao * velocidade * multiplicadorTempo * Time.deltaTime);
        if (Input.GetKey(KeyCode.LeftShift))
        {
            multiplicadorTempo = 0.5f;
        }

        //Atividade 13
        if (Input.GetKeyDown(KeyCode.Z))
        {
            transform.Translate(direcao * 3f);
        }

        //Atividade 14
        tempoSobrevivido += Time.deltaTime;

        //Atividade 15 
        if (transform.position.x > 5f)
        {
            velocidade = -Mathf.Abs(velocidade); // Força ir para a esquerda
        }
        else if (transform.position.x < -5f)
        {
            velocidade = Mathf.Abs(velocidade); // Força ir para a direita
        }


    }
}
