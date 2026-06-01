using StackExchange.Redis;

namespace MvcAWSElastiCache.Helpers
{
    public class HelperCache
    {
        private static Lazy<ConnectionMultiplexer> CreateConnection = new Lazy<ConnectionMultiplexer>(() =>
        {
            //NUESTRA CADENA DE CONEXION...
            string connectionString = @"cache-coches.nyxurf.ng.0001.use1.cache.amazonaws.com:6379";
            return ConnectionMultiplexer.Connect(connectionString);
        });

        public static ConnectionMultiplexer Connection
        {
            get
            {
                return CreateConnection.Value;
            }
        }
    }
}
