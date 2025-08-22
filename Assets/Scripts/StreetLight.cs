using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StreetLight : MonoBehaviour
{
    [SerializeField] MeshRenderer _redLight;
    [SerializeField] MeshRenderer _yellowLight;
    [SerializeField] MeshRenderer _greenLight;

    [SerializeField] Material _redMaterial;
    [SerializeField] Material _yellowMaterial;
    [SerializeField] Material _greenMaterial;
    [SerializeField] Material _blackMaterial;

    [SerializeField] TextMeshProUGUI _textMesh;

    [SerializeField] float _switchtime;
   



    // Start is called before the first frame update
    void Start()
    {


        StartCoroutine(StreetLightCoroutine());


    }

    
    IEnumerator StreetLightCoroutine()
    {
        while (true)
        {
            _redLight.material = _redMaterial;
            _yellowLight.material = _blackMaterial;
            _greenLight.material = _blackMaterial;

            yield return StartCoroutine(TimerCoroutine( _switchtime));

            _redLight.material = _blackMaterial;
            _yellowLight.material = _yellowMaterial;
            _greenLight.material = _blackMaterial;


            yield return StartCoroutine(TimerCoroutine(_switchtime));
            _redLight.material = _blackMaterial;
            _yellowLight.material = _blackMaterial;
            _greenLight.material = _greenMaterial;

            yield return StartCoroutine(TimerCoroutine(_switchtime));
        }
    }

    IEnumerator TimerCoroutine(float changetime)
    {

        float timer = _switchtime;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            int minutes = Mathf.FloorToInt(timer / 60);
            int seconds = Mathf.FloorToInt(timer % 60);
            _textMesh.text = string.Format("{0:0}:{1:00}", minutes, seconds);
            yield return null;
        }


    }
}
