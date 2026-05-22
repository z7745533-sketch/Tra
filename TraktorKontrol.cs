// Traktör Hareket Kodu
public class TraktorKontrol : MonoBehaviour 
{
    // Motor Gücü ve Dönüş Hızı Ayarları
    public float motorGucu = 1500f;  // Traktör ağır olduğu için yüksek güç veriyoruz
    public float donusHizi = 35f;    // Ön tekerleklerin maksimum dönme açısı
    public float frenGucu = 3000f;

    // Eksen Girdileri (Gaz ve Direksiyon)
    private float gazInput;
    private float direksiyonInput;

    void Update() 
    {
        // 1. Oyuncunun girdilerini al (Klavyeden OK tuşları / WASD veya Mobil Butonlar)
        gazInput = Input.GetAxis("Vertical");       // İleri (1), Geri (-1)
        direksiyonInput = Input.GetAxis("Horizontal"); // Sağa (1), Sola (-1)
    }

    void FixedUpdate() 
    {
        // 2. Hareket Mantığı (Fizik motoru ile ileri-geri itme)
        if (gazInput != 0) 
        {
            // Traktörü ileri veya geri doğru hareket ettir
            transform.Translate(Vector3.forward * gazInput * motorGucu * Time.deltaTime);
        }

        // 3. Dönüş Mantığı (Kendi ekseninde sağa-sola dönme)
        if (gazInput != 0) // Traktör sadece hareket ederken dönebilsin diye
        {
            float donusYonu = direksiyonInput * donusHizi * Time.deltaTime;
            // Eğer geri gidiyorsak direksiyon yönünü tersine çevir (Gerçekçi sürüş için)
            if (gazInput < 0) 
            {
                donusYonu = -donusYonu;
            }
            transform.Rotate(0, donusYonu, 0);
        }
    }
}
