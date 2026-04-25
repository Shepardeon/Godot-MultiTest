using Godot;
using Microsoft.Extensions.DependencyInjection;
using MultiTest.scripts.extensions;
using MultiTest.services.file;
using MultiTest.services.logger;
using System;

namespace MultiTest.scenes;

/// <summary>
/// Scène principale qui contient l'ensemble du jeu et met en place les services à injecter
/// </summary>
public partial class GameContainer : Node
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void _EnterTree()
    {
        var services = new ServiceCollection();

        services.AddSingleton<ILogger, GodotLogger>()
        .AddSingleton<IFileService, JsonFileService>()
        .AddTransient(svc => GetTree());

        Services = services.BuildServiceProvider();
        ChildEnteredTree += OnChildNodeEnteredTree;
    }

    public override void _Ready()
    {
        Services.InjectInto(this);
    }

    private void OnChildNodeEnteredTree(Node child)
    {
        Services.InjectInto(child);
    }
}
