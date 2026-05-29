# Base do Código: 

 if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(velocidade, 0, 0);
        }
-Ativa o movimento do personagem por tecla, considerando a direção do controle temos a tecla D movimenta o personagem para direita.

# Mudanças para melhorar o movimento
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movimento = new Vector3(horizontal, 0, vertical);

        transform.Translate(movimento * velocidade * Time.deltaTime, Space.World);
-Faz com que o modelo ande sem deslizar para as direções que a tecla indicar. O Space.World 