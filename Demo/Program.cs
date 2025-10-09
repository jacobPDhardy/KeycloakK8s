using Csmd;
using KeycloakK8s;

Kubectl kubectl = await Kubectl.CreateAsync();
CmdOperationResult result = await kubectl.ApplyAsync();
Console.WriteLine(result.StdOutput);
Console.WriteLine(result.StdError);
Console.WriteLine(result.Success);