using Microsoft.Azure.Cosmos;

public class ContainerCosmosDB
{
    private readonly CosmosClient cosmosClient;

    public ContainerCosmosDB(CosmosClient c)
    {
        cosmosClient = c;
    }

    public async Task Handle(string containerId, string databaseId, string partitionKey)
    {
        await CreateContainer(containerId, databaseId, partitionKey);

    }
    public async Task CreateContainer(string containerId, string databaseId, string partitionKey)
    {
        try
        {
            Database database = cosmosClient.GetDatabase(databaseId);
            await database.CreateContainerIfNotExistsAsync(
                id: containerId,
                partitionKeyPath: partitionKey
                );
            Console.WriteLine($"✅ El contenedor '{containerId}' se ha encontrado con exito");
            
        }
        catch (CosmosException ex)
        {
            Console.WriteLine($"❌ Error en cosmosdb la base de datos: {ex.Message}");
            throw;
        }
    }
    
   
}