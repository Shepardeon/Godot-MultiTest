using System;

namespace MultiTest.scripts;

/// <summary>
/// Permet à une classe (exemple une node Godot) de recevoir des services
/// en injection
/// </summary>
public interface IInjectable
{
    /// <summary>
    /// Injecte le service provider pour permettre la récupération des services
    /// </summary>
    /// <param name="provider">Le service provider qui est injecté</param>
    void Inject(IServiceProvider provider);
}
