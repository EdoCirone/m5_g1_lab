using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeScripts : MonoBehaviour
{
    [SerializeField] CanvasGroup _cg;

    bool _isActive = true;

    private void Start()
    {
        if ( _cg.alpha == 1.0f )
        {
            _isActive = true;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _isActive = !_isActive;
            _cg.alpha = _isActive ? 1.0f : 0.0f;
        }



    }
}
