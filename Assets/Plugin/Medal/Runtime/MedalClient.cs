using System;
using UnityEngine;
using UnityEngine.Networking;

namespace MGI.Medal
{
    /// <summary>
    /// Sends auto-clipping events to the Medal desktop recorder running on this machine.
    /// Get your public key from the Medal Developer Portal (https://medal.tv/portal/docs/auto-clipping)
    /// </summary>
    public sealed class MedalClient
    {
        public const string DefaultEndpoint = "http://localhost:12665/api/v1/event/invoke";

        readonly string publicKey;
        readonly string endpoint;

        /// <summary>
        /// Creates a client that uses the public key set in Project Settings → Medal
        /// </summary>
        public MedalClient() : this(LoadPublicKey()) { }

        public MedalClient(string publicKey, string endpoint = DefaultEndpoint)
        {
            if (string.IsNullOrEmpty(publicKey))
                throw new ArgumentException("Medal public key is required", nameof(publicKey));

            this.publicKey = publicKey;
            this.endpoint = endpoint;
        }

        /// <summary>
        /// Trigger the Medal recorder to save a clip of the last few seconds of gameplay
        /// </summary>
        /// <param name="eventId">The event's numeric ID from the dev portal. This is what lets players toggle the event and what Medal checks against your published events.</param>
        /// <param name="eventName">The clip title. Use the same name as in the portal.</param>
        /// <param name="durationSeconds">Length of the saved clip in seconds, counted back from the moment Medal saves. Use a positive whole number, typically 15 to 60</param>
        /// <param name="captureDelayMs">Milliseconds to wait after the request before saving, so the clip includes what happens right after the event: a kill cam, a score screen, the end of an animation</param>
        public Awaitable<MedalResult> SaveClip(uint eventId, string eventName, int durationSeconds = 30, int captureDelayMs = 5000)
        {
            if (durationSeconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(durationSeconds), "Duration must be a positive integer");

            return Send(new ClipRequest
            {
                eventId = eventId.ToString(),
                eventName = eventName,
                triggerActions = new[] { "SaveClip" },
                clipOptions = new ClipOptions { duration = durationSeconds, captureDelayMs = captureDelayMs },
            });
        }

        /// <summary>
        /// Trigger the Medal recorder to save a screenshot
        /// </summary>
        /// <param name="eventId">The event's numeric ID from the dev portal. This is what lets players toggle the event and what Medal checks against your published events.</param>
        /// <param name="eventName">The clip title. Use the same name as in the portal.</param>
        public Awaitable<MedalResult> SaveScreenshot(uint eventId, string eventName)
        {
            return Send(new InvokeRequest
            {
                eventId = eventId.ToString(),
                eventName = eventName,
                triggerActions = new[] { "SaveScreenshot" },
            });
        }

        static string LoadPublicKey()
        {
            MedalSettings settings = MedalSettings.Load();
            if (settings == null || string.IsNullOrEmpty(settings.PublicKey))
                throw new InvalidOperationException("Medal public key is not set. Add it in Project Settings → Medal.");

            return settings.PublicKey;
        }

        async Awaitable<MedalResult> Send(InvokeRequest body)
        {
            using var request = UnityWebRequest.Post(endpoint, JsonUtility.ToJson(body), "application/json; charset=utf-8");
            request.SetRequestHeader("publicKey", publicKey);
            await request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError)
                return new MedalResult { errorCode = MedalResult.ConnectionFailed };

            // Both 200 and 400 responses carry a JSON body with errorCode on failure.
            MedalResult result = null;
            try
            {
                result = JsonUtility.FromJson<MedalResult>(request.downloadHandler.text);
            }
            catch (ArgumentException) { }

            return result ?? new MedalResult { errorCode = "HTTP_" + request.responseCode };
        }

        [Serializable]
        class InvokeRequest
        {
            public string eventId;
            public string eventName;
            public string[] triggerActions;
        }

        [Serializable]
        class ClipRequest : InvokeRequest
        {
            public ClipOptions clipOptions;
        }

        [Serializable]
        class ClipOptions
        {
            public int duration;
            public int captureDelayMs;
        }
    }

    /// <summary>
    /// Error code returned by the Medal API when the request fails. See <see cref="MedalResult.errorCode"/> for the original string
    /// </summary>
    public enum MedalErrorCode
    {
        None,

        /// <summary>
        /// A connection with Medal could not be established. Check that Medal is running and that the endpoint is reachable.
        /// </summary>
        ConnectionFailed,

        /// <summary>
        /// Medal has no eligible recording. Start recording your game, or use the Early Access screen-recording test for an editor or development build. Nothing was saved.
        /// </summary>
        InactiveGame,

        /// <summary>
        /// The event is not in Medal's game database yet on this build. Wait for the event's Early Access step to show Live, then restart Medal.
        /// </summary>
        UnsupportedCategory,

        /// <summary>
        /// A required body field is missing or malformed.
        /// </summary>
        InvalidModel,

        /// <summary>
        /// A required body field is missing or malformed.
        /// </summary>
        InvalidEvent,

        /// <summary>
        /// Medal could not identify the game from publicKey. The header may be missing, malformed or unrecognised, or the key lookup may have failed.
        /// </summary>
        MissingGameId,

        UnknownError,
    }

    /// <summary>
    /// Result of a Medal API request. If <see cref="success"/> is false, check <see cref="ErrorCode"/> for the reason.
    /// </summary>
    [Serializable]
    public sealed class MedalResult
    {
        /// <summary>Medal is not running or the port is unreachable.</summary>
        public const string ConnectionFailed = "CONNECTION_FAILED";

        /// <summary>
        /// True if the request was successful. If false, check <see cref="errorCode"/> for the reason.
        /// </summary>
        public bool success;

        /// <summary>
        /// Error code returned by the Medal API when the request fails. Use <see cref="ErrorCode"/> for the enum representation of this string.
        /// </summary>
        public string errorCode;

        /// <summary>
        /// List of completed actions. If the request was successful, this will include "SaveClip".
        /// </summary>
        public string[] actionsCompleted;

        /// <summary>Medal accepted the event and scheduled clip processing.</summary>
        public bool ClipScheduled => success && actionsCompleted != null && Array.IndexOf(actionsCompleted, "SaveClip") >= 0;

        /// <summary>
        /// Enum representation of the <see cref="errorCode"/> string.
        /// </summary>
        public MedalErrorCode ErrorCode
        {
            get
            {
                m_errorCode ??= errorCode switch
                {
                    ConnectionFailed => MedalErrorCode.ConnectionFailed,
                    "INACTIVE_GAME" => MedalErrorCode.InactiveGame,
                    "UNSUPPORTED_CATEGORY" => MedalErrorCode.UnsupportedCategory,
                    "INVALID_MODEL" => MedalErrorCode.InvalidModel,
                    "INVALID_EVENT" => MedalErrorCode.InvalidEvent,
                    "MISSING_GAME_ID" => MedalErrorCode.MissingGameId,
                    _ => success ? MedalErrorCode.None : MedalErrorCode.UnknownError,
                };

                return m_errorCode.Value;
            }
        }

        private MedalErrorCode? m_errorCode;
    }
}
