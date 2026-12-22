using System;
using Android.Media;
using SDE.CiudadAbierta;
using SDE.CiudadAbierta.Droid;

[assembly: Xamarin.Forms.Dependency(typeof(AudioMunicipalAndroid))]

namespace SDE.CiudadAbierta.Droid
{
    public sealed class AudioMunicipalAndroid : IAudioMunicipal
    {
        private MediaPlayer player;

        public bool Reproducir(Action alFinalizar, Action alFallar)
        {
            Detener();
            try
            {
                var nuevo = MediaPlayer.Create(Android.App.Application.Context, Resource.Raw.sintonia_municipal);
                if (nuevo == null)
                    return false;

                player = nuevo;
                nuevo.Completion += (sender, args) =>
                {
                    if (player != nuevo)
                        return;
                    Detener();
                    alFinalizar();
                };
                nuevo.Error += (sender, args) =>
                {
                    args.Handled = true;
                    if (player != nuevo)
                        return;
                    Detener();
                    alFallar();
                };
                nuevo.Start();
                return true;
            }
            catch (Java.Lang.IllegalStateException)
            {
                Detener();
                return false;
            }
        }

        public void Detener()
        {
            var actual = player;
            player = null;
            if (actual == null)
                return;

            actual.Release();
            actual.Dispose();
        }
    }
}
