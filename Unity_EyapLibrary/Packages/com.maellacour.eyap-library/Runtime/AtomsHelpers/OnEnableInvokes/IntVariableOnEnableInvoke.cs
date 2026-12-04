namespace EyapLibrary.AtomsHelpers.OnEnableInvokes
{
	using UnityAtoms.BaseAtoms;
	using UnityEngine.Events;

	/// <summary>
	/// Invokes a Unity Event with the value of a int variable each time the component is enabled.
	/// </summary>
	public sealed class IntVariableOnEnableInvoke : AtomVariableOnEnableInvoke<int, IntVariable, UnityEvent<int>>
	{ }
}
