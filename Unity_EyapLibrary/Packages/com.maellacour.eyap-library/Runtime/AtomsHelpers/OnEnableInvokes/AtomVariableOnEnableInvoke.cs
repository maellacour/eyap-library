namespace EyapLibrary.AtomsHelpers.OnEnableInvokes
{
	using UnityAtoms;
	using UnityEngine;
	using UnityEngine.Events;

	/// <summary>
	/// Invokes a Unity Event with the value of an Atoms variable each time the component is enabled.
	/// </summary>
	/// <typeparam name="T">Type of the value held by the Atoms variable.</typeparam>
	/// <typeparam name="V">Type of the Atoms variable.</typeparam>
	/// <typeparam name="UER">Type of the Unity Event response.</typeparam>
	public abstract class AtomVariableOnEnableInvoke<T, V, UER> : MonoBehaviour
		where V : AtomBaseVariable<T>
		where UER : UnityEvent<T>
	{

		/// <summary>
		/// The Atoms variable whose value is sent.
		/// </summary>
		[SerializeField] protected V _variable;

		/// <summary>
		/// The Unity Event responses.
		/// NOTE: This variable is public due to this bug: https://issuetracker.unity3d.com/issues/events-generated-by-the-player-input-component-do-not-have-callbackcontext-set-as-their-parameter-type. Will be changed back to private when fixed (this could happen in a none major update).
		/// </summary>
		public UER _unityEventResponse = null;

		/// <summary>
		/// Invokes the response with the current value of the variable.
		/// </summary>
		protected virtual void OnEnable()
		{
			_unityEventResponse?.Invoke(_variable.Value);
		}
	}
}
