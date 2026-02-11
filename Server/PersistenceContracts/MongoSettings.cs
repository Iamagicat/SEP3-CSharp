namespace PersistenceContracts;

public class MongoSettings
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string ChatsCollectionName { get; set; } = "chats";
    public string MessagesCollectionName { get; set; } = "messages";
}