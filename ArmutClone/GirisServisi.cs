using System;

namespace ArmutClone
{
    public class GirisServisi
    {
        public bool GirişYaptıMı { get; set; } = false;
        public string AdSoyad { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;

        public event Action? OnChange;

        public void GirişYap(string adSoyad, string email, string rol)
        {
            GirişYaptıMı = true;
            AdSoyad = adSoyad;
            Email = email;
            Rol = rol;
            NotifyStateChanged();
        }

        public void ÇıkışYap()
        {
            GirişYaptıMı = false;
            AdSoyad = string.Empty;
            Email = string.Empty;
            Rol = string.Empty;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}