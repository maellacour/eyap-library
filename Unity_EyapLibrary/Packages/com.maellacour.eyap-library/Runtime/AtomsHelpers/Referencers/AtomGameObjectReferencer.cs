namespace EyapLibrary.AtomsHelpers.Referencers
{
	using UnityEngine;
	using UnityAtoms.BaseAtoms;

	/// <summary>
	/// Stores its GameObject in a GameObject Atoms variable on Awake,
	/// so other objects can reach it through the variable.
	/// </summary>
	public class AtomGameObjectReferencer : MonoBehaviour
	{
		[SerializeField] private GameObjectVariable _gameObjectVariableRef;

		void Awake()
		{
			if (_gameObjectVariableRef.Value != null)
			{
				Debug.LogWarning("GameObjectReferencer: GameObject variable was already set. Overwriting.");
			}
			_gameObjectVariableRef.SetValue(gameObject);
		}
	}
}
