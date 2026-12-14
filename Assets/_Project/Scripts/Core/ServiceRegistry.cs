using System;
using System.Collections.Generic;

namespace MovingShpheres.Core
{
    public sealed class ServiceRegistry
    {
        private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

        public void Register<T>(T service) where T : class
        {
            services[typeof(T)] = service;
        }

        public T Resolve<T>() where T : class
        {
            object service;
            return services.TryGetValue(typeof(T), out service) ? service as T : null;
        }

        public bool TryResolve<T>(out T service) where T : class
        {
            service = Resolve<T>();
            return service != null;
        }
    }
}

