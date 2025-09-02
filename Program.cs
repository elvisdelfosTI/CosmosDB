using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Core;
using System;
using System.Threading.Tasks;

class Program
{
    private static CosmosClient cosmosClient;

    static async Task Main(string[] args)
    {
        DotNetEnv.Env.Load();
        string endpointUri = Environment.GetEnvironmentVariable("ENDPOINT_URI");
        string primaryKey = Environment.GetEnvironmentVariable("PRIMARY_KEY");


        cosmosClient = new CosmosClient(endpointUri, primaryKey);

        //Crear, mira  e edita una bd 
        var db = new DatabaseCosmosDB(cosmosClient);
        await db.CreateDB("Marvel-db");

        //Crea una containaer
        var container = new ContainerCosmosDB(cosmosClient);
        await container.CreateContainer("Hero", "Marvel-db", "/id");

        var element = new ElementCosmosDB(cosmosClient);

        // //crea un nuevo elemento
        // var nuevoHeroe = new
        // {
        //     id = "hero002",
        //     nombre = "Superman",
        //     poder = "Super fuerza, vuelo, visión láser",
        //     universo = "DC"
        // };
        // await element.Create(nuevoHeroe, new PartitionKey(nuevoHeroe.id));

        //buscar 
        var findme = await element.Search("hero002", "hero002");
        Console.WriteLine(findme);

    }
}
