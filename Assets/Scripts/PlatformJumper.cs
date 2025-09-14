using UnityEngine;

public class PlatformJumper : MonoBehaviour
{
    public float m_AnimateSpeed = 1f;
    public float m_LinearAmplitude = 2f;
    public float m_Direction = 0.0f;

  
    private float time = 0f;

 

    void FixedUpdate()
    {
  

        // Calculate linear offset.
        var direction = m_Direction * Mathf.Deg2Rad;
        var amplitude = Mathf.PingPong(Mathf.Sin(time) * m_LinearAmplitude, m_LinearAmplitude);


        // Increase time.
        time += (m_AnimateSpeed / m_LinearAmplitude) * Time.deltaTime;
    }

}
