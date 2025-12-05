using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MiWebRazor.Pages
{
    public class ContactoModel : PageModel
    {
        [BindProperty]
        public string Nombre { get; set; }

        [BindProperty]
        public string Correo { get; set; }

        [BindProperty]
        public string Mensaje { get; set; }

        public bool MensajeEnviado { get; set; } = false;

        public void OnGet()
        {
        }

        public void OnPost()
        {
            // Aquí más adelante puedes guardar en BD
            MensajeEnviado = true;
        }
    }
}
