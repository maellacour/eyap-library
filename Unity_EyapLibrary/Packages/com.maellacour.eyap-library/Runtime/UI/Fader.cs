namespace EyapLibrary.UI
{
	using System.Collections;
	using UnityEngine;
	using UnityEngine.UI;
	using UnityAtoms.BaseAtoms;

	/// <summary>
	/// Fades a UI image in and out, then raises a bool event: true after a fade in, false after a fade out.
	/// </summary>
	public class Fader : MonoBehaviour
	{
		[SerializeField] private Image _fadeImage;
		[SerializeField] private Color _fadeColor = Color.black;
		[SerializeField] private float _fadeDuration;

		[SerializeField] private BoolEvent _fadeCompleted;

		private Coroutine _runningFade;

		/// <summary>
		/// Fade to the fade color or to clear.
		/// </summary>
		/// <param name="isFadingIn">True to fade from clear to the fade color, false to fade from the fade color to clear.</param>
		public void Fade(bool isFadingIn) => StartFade(FadeCoroutine(isFadingIn));
		/// <summary>
		/// Fade from clear to the fade color.
		/// </summary>
		public void FadeIn() => StartFade(FadeCoroutine(true));
		/// <summary>
		/// Fade from the fade color to clear.
		/// </summary>
		public void FadeOut() => StartFade(FadeCoroutine(false));
		/// <summary>
		/// Fade from clear to the fade color, then back to clear once the first fade ends.
		/// </summary>
		public void FadeInOut() => StartFade(FadeSequenceCoroutine(true));
		/// <summary>
		/// Fade from the fade color to clear, then back to the fade color once the first fade ends.
		/// </summary>
		public void FadeOutIn() => StartFade(FadeSequenceCoroutine(false));

		/// <summary>
		/// Starts a fade, replacing the one still running if any.
		/// </summary>
		private void StartFade(IEnumerator fade)
		{
			if (_runningFade != null)
			{
				StopCoroutine(_runningFade);
			}
			_runningFade = StartCoroutine(fade);
		}

		IEnumerator FadeSequenceCoroutine(bool isFadeInFirst)
		{
			yield return FadeCoroutine(isFadeInFirst);
			yield return FadeCoroutine(!isFadeInFirst);
		}

		IEnumerator FadeCoroutine(bool isFadeIn)
		{
			for (float i = 0; i <= 1; i += Time.unscaledDeltaTime / _fadeDuration)
			{
				SetFadeAlpha(isFadeIn ? i : 1 - i);
				yield return null;
			}
			SetFadeAlpha(isFadeIn ? 1 : 0);

			_fadeCompleted.Raise(isFadeIn);
		}

		private void SetFadeAlpha(float alpha)
		{
			_fadeImage.color = new Color(_fadeColor.r, _fadeColor.g, _fadeColor.b, alpha);
		}
	}
}
