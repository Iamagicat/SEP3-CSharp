using Grpc.Net.Client;
using GrpcAPI.Protos;

namespace GrpcAPI;

public class FindMyClubGrpcClient
{
    private readonly FindMyClubProtoService.FindMyClubProtoServiceClient _client;

    public FindMyClubGrpcClient()
    {
        var channel = GrpcChannel.ForAddress("http://localhost:6565"); //TODO correct port?
        _client = new FindMyClubProtoService.FindMyClubProtoServiceClient(channel);
    }

    public async Task<ResponseProto> SendRequestAsync(RequestProto request)
    {
        return await _client.SendRequestAsync(request);
    }
}