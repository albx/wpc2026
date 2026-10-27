using System.ComponentModel.DataAnnotations;

namespace Conference.Web.ViewModels;

// Si riusa identico nella versione Blazor.
public class FeedbackInputModel
{
    [Display(Name = "Voto")]
    [Required(ErrorMessage = "Scegli un voto.")]
    [Range(1, 5, ErrorMessage = "Il voto va da {1} a {2}.")]
    public int? Rating { get; set; }

    [Display(Name = "Commento")]
    [Required(ErrorMessage = "Il commento è obbligatorio.")]
    [StringLength(500, MinimumLength = 10, ErrorMessage = "Il commento deve avere tra {2} e {1} caratteri.")]
    public string? Comment { get; set; }

    [Display(Name = "Il tuo nome (facoltativo)")]
    [StringLength(50, ErrorMessage = "Il nome può avere al massimo {1} caratteri.")]
    public string? AuthorName { get; set; }
}
