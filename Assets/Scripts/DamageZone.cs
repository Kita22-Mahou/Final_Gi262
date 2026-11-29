using UnityEngine;
using System.Collections.Generic;

public class DamageZone : MonoBehaviour
{
    [SerializeField] private int damage = 5;            // ดาเมจต่อ 1 จังหวะ
    [SerializeField] private float tickInterval = 1f;   // ห่างกันกี่วินาทีต่อจังหวะ
    [SerializeField] private bool affectEnemies = false; // ติ๊กถ้าอยากให้ Enemy เจ็บด้วย

    private List<Character> inside = new List<Character>();   // รายชื่อคนที่ยืนอยู่ในโซน
    private float timer;

    void OnTriggerEnter2D(Collider2D col)
    {
        Character c = col.GetComponent<Character>();
        if (c == null) return;                       // ไม่ใช่ตัวละคร ข้ามไป
        if (!affectEnemies && c is Enemy) return;    // ไม่ให้ Enemy เจ็บ (ถ้าไม่ได้ติ๊ก)

        if (!inside.Contains(c)) //Searching
            inside.Add(c); // เข้าโซน = ลงชื่อ
    }

    void OnTriggerExit2D(Collider2D col)
    {
        Character c = col.GetComponent<Character>();
        if (c != null)
            inside.Remove(c); // ออกจากโซน = ขีดชื่อออก 
    }

    void Update()
    {
        // เก็บกวาด:ตัวที่ตายแล้ว
        for (int i = inside.Count - 1; i >= 0; i--)
        {
            if (inside[i] == null)
                inside.RemoveAt(i);
        }

        // ไม่มีใครในโซน ไม่ต้องนับเวลา
        if (inside.Count == 0)
        {
            timer = 0f;
            return;
        }

        timer += Time.deltaTime;
        if (timer >= tickInterval)
        {
            timer = 0f;
            foreach (Character c in inside)
                c.TakeDamage(damage);
        }
    }
}
