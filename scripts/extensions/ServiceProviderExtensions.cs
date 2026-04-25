using System;
using Godot;

namespace MultiTest.scripts.extensions;

public static class ServiceProviderExtensions
{
    /// <summary>
    /// Injecte le service provider dans une node ainsi que l'ensemble de ses nodes enfants
    /// </summary>
    /// <param name="serviceProvider">Le service provider à injecter</param>
    /// <param name="node">La node à injecter</param>
    public static void InjectInto(this IServiceProvider serviceProvider, Node node)
    {
        if (node is IInjectable injectable)
        {
            injectable.Inject(serviceProvider);
        }

        foreach (var child in node.GetChildren())
        {
            serviceProvider.InjectInto(child);
        }
    }
}
