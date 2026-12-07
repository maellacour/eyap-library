namespace EyapLibrary.AtomsHelpers.OnEnableInvokes
{
	using UnityAtoms.BaseAtoms;
	using UnityEngine;
	using UnityEngine.Events;

	/// <summary>
	/// Invokes a Unity Event with the value of a Vector2 variable each time the component is enabled.
	/// </summary>
	public sealed class Vector2VariableOnEnableInvoke : AtomVariableOnEnableInvoke<Vector2, Vector2Variable, UnityEvent<Vector2>>
	{ }
}
