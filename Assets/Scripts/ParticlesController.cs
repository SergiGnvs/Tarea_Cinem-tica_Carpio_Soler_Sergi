using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticlesController : MonoBehaviour
{

    [Header("Parameters")]
    [SerializeField] int numeroParticulas;
    [SerializeField] float velocidadInicial;
    [SerializeField] float anguloInicial;
    [SerializeField] float tiempoVida;
    [SerializeField] float gravedad;

    public GameObject particulaPrefab;
    public List<GameObject> particulas = new List<GameObject>();



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {

            CreateParticleExplosion();
        }

        for (int i = particulas.Count - 1; i>= 0; i--)
        {
            ParticleScript p = particulas[i].GetComponent<ParticleScript>();
            UpdateParticlePosition(p, Time.deltaTime);

            if(p.tiempoActiva > p.tiempoVida)
            {
                Destroy(particulas[i]);
                particulas.RemoveAt(i);
            }
        }

    }

    public void CreateParticleExplosion()
    {
        for(int i = 0; i < numeroParticulas; i++)
        {
            GameObject nuevaParticula = Instantiate(particulaPrefab, transform.position, Quaternion.identity);
            ParticleScript p = nuevaParticula.GetComponent<ParticleScript>();

            p.velocidadInicial = velocidadInicial + Random.Range(-2f, 2f);
            p.anguloInicial = anguloInicial + Random.Range(-20f, 20f);
            p.gravedad = gravedad;
            p.tiempoActiva = 0f;
            particulas.Add(nuevaParticula);
        }

    }

    public void UpdateParticlePosition(ParticleScript p, float deltaTime)
    {
        p.tiempoActiva += deltaTime;
        float anguloRad = p.anguloInicial * Mathf.Deg2Rad;

        float vx = p.velocidadInicial * Mathf.Cos(anguloRad);
        float vy = p.velocidadInicial * Mathf.Sin(anguloRad);
        float t = p.tiempoActiva;
        float x = p.posicionInicial.x + vx * t;
        float y = p.posicionInicial.y + (vy * t) - (0.5f * p.gravedad * t * t);
        p.transform.position = new Vector3(x, y, 0);

        p.posicionInicial = transform.position;
        p.tiempoVida = tiempoVida + Random.Range(1f, 5f);

    }




}
