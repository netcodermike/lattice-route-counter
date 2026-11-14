using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    var width=input.GetProperty("width").GetInt32();
    var height=input.GetProperty("height").GetInt32();
    if(width<0||width>300||height<0||height>300) throw new ArgumentException("Each dimension must be 0 to 300");
    var blocked=new HashSet<(int,int)>();
    foreach(var point in input.GetProperty("blocked").EnumerateArray())
    {
        if(point.GetArrayLength()!=2) throw new ArgumentException("Expected coordinate pair");
        var x=point[0].GetInt32();
        var y=point[1].GetInt32();
        if(x<0||x>width||y<0||y>height) throw new ArgumentException("Obstacle is outside the grid");
        blocked.Add((x,y));
    }
    var counts=new System.Numerics.BigInteger[width+1];
    counts[0]=1;
    for(var y=0;y<=height;y++)
        for(var x=0;x<=width;x++)
            if(blocked.Contains((x,y))) counts[x]=0;
            else if(x>0) counts[x]+=counts[x-1];
    return new { routes=counts[width].ToString(), blocked=blocked.Count };
}
