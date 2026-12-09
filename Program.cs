using System.Text.Json;
using System.Text;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or FormatException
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
    string routes = counts[width].ToString();
    if (input.TryGetProperty("includePath", out var includePath) && includePath.GetBoolean())
        return new { routes, blocked=blocked.Count, examplePath=ExamplePath(width,height,blocked) };
    return new { routes, blocked=blocked.Count };
}

static string? ExamplePath(int width, int height, HashSet<(int,int)> blocked)
{
    var canFinish = new bool[width+1,height+1];
    for (int y=height; y>=0; y--)
        for (int x=width; x>=0; x--)
            canFinish[x,y] = !blocked.Contains((x,y)) && (x==width && y==height
                || x<width && canFinish[x+1,y] || y<height && canFinish[x,y+1]);
    if (!canFinish[0,0]) return null;
    var steps = new StringBuilder(width+height);
    int column=0, row=0;
    while (column!=width || row!=height)
    {
        if (column<width && canFinish[column+1,row]) { steps.Append('R'); column++; }
        else { steps.Append('U'); row++; }
    }
    return steps.ToString();
}
