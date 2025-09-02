using Azure;
using Microsoft.Azure.Cosmos;

public class ElementCosmosDB
{
    private readonly CosmosClient c;

    public ElementCosmosDB(CosmosClient cc)
    {
        c = cc;
    }

    public async Task Create(dynamic T, PartitionKey p)
    {
        try
        {
            Container container = c.GetContainer("Marvel-db", "Hero");
            var response = await container.CreateItemAsync(T, p);
            Console.WriteLine($"✅ El elemento '{T}' se ha creado con exito");

        }
        catch (System.Exception e)
        {
            Console.WriteLine(e.Message);
            throw;
        }
    }
    public async Task<dynamic> Search(string id, string partitionKey)
    {
        try
        {
            Container container = c.GetContainer("Marvel-db", "Hero");
            var response = await container.ReadItemAsync<dynamic>(
                id,
                new PartitionKey(partitionKey)
            );

            return new
            {
                Data = response.Resource,
                StatusCode = response.StatusCode
            };
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine(ex);
            throw;
        }

    }
}

