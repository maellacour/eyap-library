namespace EyapLibrary.AtomsHelpers.OnEnableInvokes
{
	using UnityAtoms.BaseAtoms;
	using UnityEngine.Events;

	/// <summary>
	/// Invokes a Unity Event with the value of a string variable each time the component is enabled.
	/// </summary>
	public sealed class StringVariableOnEnableInvoke : AtomVariableOnEnableInvoke<string, StringVariable, UnityEvent<string>>
	{ }
}
