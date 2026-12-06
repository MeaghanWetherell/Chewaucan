using System;
using System.Collections;
using System.Collections.Generic;
using ScriptTags;
using UnityEngine;

//deprecated, resets the player when they get too close to a snake
public class SnakeKill : MonoBehaviour
{
    public CourseManager manager;

    public AudioSource bite;

    public Animator anim;
    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Player>() != null)
        {
            StartCoroutine(LoseCoroutine());
        }
    }

    private IEnumerator LoseCoroutine()
    {
        anim.SetBool("Strike", true);
        bite.Play();
        yield return new WaitForSeconds(0.2f);
        manager.Reset(LanguageManager.GetLanguageObj().rattlesnake); //"You were bitten by a rattlesnake! Watch out!"
    }
}