using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FilmArsivi.Models;

// Bu sınıf bir "Film" verisini temsil eder.
// Her property (özellik) veritabanında bir sütuna karşılık gelir.
public class Movie
{
    // Birincil anahtar (Primary Key) — EF Core "Id" adını görünce otomatik PK yapar
    public int Id { get; set; }

    // [Required] = Boş geçilemez | [StringLength] = Maksimum karakter sayısı
    [Required(ErrorMessage = "Film adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Film adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Film Adı")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tür zorunludur.")]
    [Display(Name = "Tür")]
    public string Genre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yönetmen adı zorunludur.")]
    [Display(Name = "Yönetmen")]
    public string Director { get; set; } = string.Empty;

    // [Range] = Minimum ve maksimum değer aralığını belirler
    [Required(ErrorMessage = "Yayın yılı zorunludur.")]
    [Range(1800, 2100, ErrorMessage = "Yayın yılı 1800 ile 2100 arasında olmalıdır.")]
    [Display(Name = "Yayın Yılı")]
    public int ReleaseYear { get; set; }

    [Required(ErrorMessage = "Puan zorunludur.")]
    [Range(0.0, 10.0, ErrorMessage = "Puan 0 ile 10 arasında olmalıdır.")]
    [Display(Name = "Puan")]
    public double Rating { get; set; }

    // Veritabanında resmin dosya adını tutarız (örn: "abc123.jpg")
    // Nullable string çünkü afiş yüklemek zorunlu değil
    [Display(Name = "Afiş")]
    public string? PosterImagePath { get; set; }

    // Favori mi? true = favori, false = normal
    [Display(Name = "Favori")]
    public bool IsFavorite { get; set; } = false;

    // [NotMapped] = Bu alan veritabanına kaydedilmez!
    // Sadece kullanıcının yüklediği resim dosyasını controller'a taşımak için kullanılır.
    [NotMapped]
    [Display(Name = "Afiş Yükle")]
    public IFormFile? ImageUpload { get; set; }
}
