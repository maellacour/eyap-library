namespace EyapLibrary.AtomsHelpers.OnEnableInvokes
{
	using UnityAtoms.BaseAtoms;
	using UnityEngine;
	using UnityEngine.Events;

	/// <summary>
	/// Invokes a Unity Event with the value of a Vector3 variable each time the component is enabled.
	/// </summary>
	public sealed class Vector3VariableOnEnableInvoke : AtomVariableOnEnableInvoke<Vector3, Vector3Variable, UnityEvent<Vector3>>
	{ }
}
