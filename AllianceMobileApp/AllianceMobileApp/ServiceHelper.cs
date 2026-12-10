using System;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp
{
    public static class ServiceHelper
    {
        private static IServiceProvider? Current => Application.Current?.Handler.MauiContext?.Services;
        public static T GetService<T>() => (T)Current!.GetService(typeof(T))!;
    }
}
