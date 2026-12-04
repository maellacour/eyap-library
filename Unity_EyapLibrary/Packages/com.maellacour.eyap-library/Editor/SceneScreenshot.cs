namespace EyapLibrary.Editor
{
	using System;
	using System.IO;
	using UnityEditor;
	using UnityEditor.ShortcutManagement;
	using UnityEngine;

	/// <summary>
	/// Editor tool that captures the Scene View and the Game View as timestamped PNG files,
	/// saved in the Screenshots folder at the project root.
	/// </summary>
	public static class SceneScreenshot
	{
		// Anchored to the Unity project root (next to Assets/, Packages/, etc.)
		private static string OutputDir => Path.Combine(Application.dataPath, "..", "Screenshots");

		[Shortcut("Screenshots/Take Both", KeyCode.S, ShortcutModifiers.Control | ShortcutModifiers.Alt)]
		[MenuItem("Tools/EyapLibrary/Screenshots/Both")]
		private static void TakeBoth()
		{
			TakeSceneViewCapture();
			TakeGameViewCapture();
		}

		[MenuItem("Tools/EyapLibrary/Screenshots/Scene View")]
		private static void TakeSceneViewCapture()
		{
			var sceneView = SceneView.lastActiveSceneView;
			if (sceneView == null)
			{
				Debug.LogWarning("[SceneScreenshot] No active Scene View found.");
				return;
			}

			// Pixel size of the view, which differs from its size in points on scaled displays.
			Camera sceneCamera = sceneView.camera;
			SaveCameraCapture(sceneCamera, sceneCamera.pixelWidth, sceneCamera.pixelHeight, "SceneView");
		}

		[MenuItem("Tools/EyapLibrary/Screenshots/Game View")]
		private static void TakeGameViewCapture()
		{
			var cam = Camera.main ?? FindFirstActiveCamera();
			if (cam == null)
			{
				Debug.LogWarning("[SceneScreenshot] No active camera found for Game View.");
				return;
			}

			// Screen.width/height give the size of the editor window that is drawing, not the Game View.
			Vector2 gameViewSize = Handles.GetMainGameViewSize();
			SaveCameraCapture(cam, (int)gameViewSize.x, (int)gameViewSize.y, "GameView");
		}

		private static Camera FindFirstActiveCamera()
		{
			foreach (var cam in Camera.allCameras)
				if (cam.enabled) return cam;
			return null;
		}

		private static void SaveCameraCapture(Camera cam, int width, int height, string label)
		{
			var rt = new RenderTexture(width, height, 24);
			var prevTarget = cam.targetTexture;
			cam.targetTexture = rt;
			cam.Render();
			cam.targetTexture = prevTarget;

			RenderTexture.active = rt;
			var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
			tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
			tex.Apply();
			RenderTexture.active = null;
			UnityEngine.Object.DestroyImmediate(rt);

			Directory.CreateDirectory(OutputDir);

			string path = Path.Combine(OutputDir, $"{label}_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png");
			File.WriteAllBytes(path, tex.EncodeToPNG());
			UnityEngine.Object.DestroyImmediate(tex);

			Debug.Log($"[SceneScreenshot] {label} saved to {Path.GetFullPath(path)}");
		}
	}
}
