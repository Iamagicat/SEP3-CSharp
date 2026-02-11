using Entities;
using Google.Protobuf.WellKnownTypes;
using GrpcAPI.Protos;
using RepositoryContracts;

namespace GrpcAPI.Services;

public class ClubServiceProto : IClubRepository
{
    private readonly FindMyClubGrpcClient _client;
    
    public ClubServiceProto(FindMyClubGrpcClient client)
    {
        _client = client;
    }

    public async Task<Club> CreateAsync(Club club)
    {
        var proto = new ClubProto()
        {
            Id = club.Id,
            Name = club.Name,
            Location = club.Location,
            Category = club.Category,
            Description = club.Description
        };
        var request = MakeProtoClubRequest(action: ActionTypeProto.ActionCreate,
            proto: proto);
        var response = await _client.SendRequestAsync(request);
        ClubProto created = response.Payload.Unpack<ClubProto>();
        return new Club
        {
            Id = created.Id,
            Name = created.Name,
            Location = created.Location,
            Category = created.Category,
            Description = created.Description
        };
    }
   
    public async Task<Club?> GetSingle(int id)
    {
        var proto = new ClubProto()
        {
            Id = id
        };
        var request = MakeProtoClubRequest(action: ActionTypeProto.ActionGet,
            proto: proto);
        var response = await _client.SendRequestAsync(request);
        ClubProto fetched = response.Payload.Unpack<ClubProto>();
        return new Club
        {
            Id = fetched.Id,
            Name = fetched.Name,
            Location = fetched.Location,
            Category = fetched.Category,
            Description = fetched.Description
        };
    }

    public async Task<bool> UpdateContentAsync(Club club)
    {
        var proto = new ClubProto()
        {
            Id = club.Id,
            Name = club.Name,
            Location = club.Location,
            Category = club.Category,
            Description = club.Description
        };
        var request = MakeProtoClubRequest(action: ActionTypeProto.ActionUpdate,
            proto: proto);
        await _client.SendRequestAsync(request);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var proto = new ClubProto()
        {
            Id = id
        };
        var request = MakeProtoClubRequest(action: ActionTypeProto.ActionDelete,
            proto: proto);
        await _client.SendRequestAsync(request);
        return true;
    }

    public async Task<List<Club>> GetManyAsync()
    {
        RequestProto request = new()
        {
            Action = ActionTypeProto.ActionList,
            Handler = HandlerTypeProto.HandlerClub,
            Payload = Any.Pack(new ClubProto()
            {
                Name = "default",
            })
        };

        try
        {
            var response = await _client.SendRequestAsync(request);
            
            if (response.Payload.Is(StringValue.Descriptor))
            {
                var errorMsg = response.Payload.Unpack<StringValue>();
                throw new Exception($"gRPC error from Java server: {errorMsg.Value}");
            }
            
            ClubListProto received = response.Payload.Unpack<ClubListProto>();

            List<Club> clubs = new();

            foreach (ClubProto club in received.Clubs)
            {
                clubs.Add(new Club()
                {
                    Id = club.Id,
                    Name = club.Name,
                    Location = club.Location,
                    Category = club.Category,
                    Description = club.Description
                });
            }
            
            return clubs;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetManyAsync: {ex.Message}");
            throw;
        }
    }
    private RequestProto MakeProtoClubRequest(ActionTypeProto action, ClubProto proto)
    {
        return new RequestProto()
        {
            Action = action,
            Handler = HandlerTypeProto.HandlerClub,
            Payload = Any.Pack(proto)
        };
    }
}