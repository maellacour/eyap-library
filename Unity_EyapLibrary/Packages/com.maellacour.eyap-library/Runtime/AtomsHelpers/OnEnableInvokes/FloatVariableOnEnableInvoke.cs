namespace EyapLibrary.AtomsHelpers.OnEnableInvokes
{
	using UnityAtoms.BaseAtoms;
	using UnityEngine.Events;

	/// <summary>
	/// Invokes a Unity Event with the value of a float variable each time the component is enabled.
	/// </summary>
	public sealed class FloatVariableOnEnableInvoke : AtomVariableOnEnableInvoke<float, FloatVariable, UnityEvent<float>>
	{ }
}
