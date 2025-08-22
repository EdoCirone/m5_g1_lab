using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FadeScripts : MonoBehaviour
{
    [SerializeField] CanvasGroup _cg;

    bool _isActive = true;
    [SerializeField] float _fadeTime;
    Coroutine _fadeCoroutine;

    private void Awake()
    {
        if (_cg == null)
        {
            _cg = GetComponent<CanvasGroup>();
        }

    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _isActive = !_isActive;
           _fadeCoroutine = StartCoroutine(Fade(_isActive ? 1f : 0f));
        }

    }

    IEnumerator Fade(float TarghetAlpha)
    {
        float startAlpha = _cg.alpha;
        float time = 0f;

        while (time < _fadeTime)
        {
            time += Time.deltaTime;
            _cg.alpha = Mathf.Lerp(startAlpha, TarghetAlpha, time);
            yield return null;
        }


    }
}

