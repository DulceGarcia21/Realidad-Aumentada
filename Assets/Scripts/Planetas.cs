using UnityEngine;
using TMPro; // Requerido en Unity 6 para TextMeshPro

public class Planetas : MonoBehaviour
{
    public GameObject planeta; 
    public TextMeshProUGUI textoPlaneta; 

    // Materiales de los planetas
    public Material matMercurio, matVenus, matTierra, matMarte, matJupiter, matSaturno, matUrano, matNeptuno, matPluton;

    // Componente de audio y clips de sonido/voz
    public AudioSource fuenteAudio;
    public AudioClip audioMercurio, audioVenus, audioTierra, audioMarte, audioJupiter, audioSaturno, audioUrano, audioNeptuno, audioPluton;

    private int contador = 0;

    void Start()
    {
        planeta.SetActive(false);
        textoPlaneta.gameObject.SetActive(false);
    }

    void Update()
    {
        if (contador > 0)
        {
            planeta.SetActive(true);
            textoPlaneta.gameObject.SetActive(true);
        }
    }

    public void BotonSiguiente()
    {
        if (contador < 9)
            contador++;
        else
            contador = 1; // Reinicia al primer planeta después del último

        DibujarPlaneta();
    }

    public void BotonAnterior()
    {
        if (contador > 1)
            contador--;
        else
            contador = 9; // Salta al último si está en el primero

        DibujarPlaneta();
    }

    private void DibujarPlaneta()
    {
        switch (contador)
        {
            case 1:
                planeta.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                planeta.GetComponent<Renderer>().material = matMercurio;
                textoPlaneta.text = "Mercurio";
                ReproducirAudio(audioMercurio);
                break;
            case 2:
                planeta.transform.localScale = new Vector3(1f, 1f, 1f);
                planeta.GetComponent<Renderer>().material = matVenus;
                textoPlaneta.text = "Venus";
                ReproducirAudio(audioVenus);
                break;
            case 3:
                planeta.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
                planeta.GetComponent<Renderer>().material = matTierra;
                textoPlaneta.text = "Tierra";
                ReproducirAudio(audioTierra);
                break;
            case 4:
                planeta.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
                planeta.GetComponent<Renderer>().material = matMarte;
                textoPlaneta.text = "Marte";
                ReproducirAudio(audioMarte);
                break;
            case 5:
                planeta.transform.localScale = new Vector3(4f, 4f, 4f);
                planeta.GetComponent<Renderer>().material = matJupiter;
                textoPlaneta.text = "Júpiter";
                ReproducirAudio(audioJupiter);
                break;
            case 6:
                planeta.transform.localScale = new Vector3(3f, 3f, 3f);
                planeta.GetComponent<Renderer>().material = matSaturno;
                textoPlaneta.text = "Saturno";
                ReproducirAudio(audioSaturno);
                break;
            case 7:
                planeta.transform.localScale = new Vector3(2f, 2f, 2f);
                planeta.GetComponent<Renderer>().material = matUrano;
                textoPlaneta.text = "Urano";
                ReproducirAudio(audioUrano);
                break;
            case 8:
                planeta.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
                planeta.GetComponent<Renderer>().material = matNeptuno;
                textoPlaneta.text = "Neptuno";
                ReproducirAudio(audioNeptuno);
                break;
            case 9:
                planeta.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
                planeta.GetComponent<Renderer>().material = matPluton;
                textoPlaneta.text = "Plutón";
                ReproducirAudio(audioPluton);
                break;
        }
    }

    private void ReproducirAudio(AudioClip clip)
    {
        if (fuenteAudio != null && clip != null)
        {
            fuenteAudio.Stop(); // Detiene el audio anterior para que no se encimen
            fuenteAudio.PlayOneShot(clip); // Reproduce el nuevo clip
        }
    }
}
