using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using Flurl.Http.Content;
using Flurl.Util;

namespace Flurl.Http
{
	/// <summary>
	/// Extension methods off HttpRequestMessage and HttpResponseMessage.
	/// </summary>
	public static class HttpMessageExtensions
	{
		/// <summary>
		/// Set a header on this HttpRequestMessage (default), or its Content property if it's a known content-level header.
		/// No validation. Overwrites any existing value(s) for the header. 
		/// </summary>
		/// <param name="request">The HttpRequestMessage.</param>
		/// <param name="name">The header name.</param>
		/// <param name="value">The header value.</param>
		/// <param name="createContentIfNecessary">If it's a content-level header and there is no content, this determines whether to create an empty HttpContent or just ignore the header.</param>
		public static void SetHeader(this HttpRequestMessage request, string name, object value, bool createContentIfNecessary = true) {
			new HttpMessage(request).SetHeader(name, value, createContentIfNecessary);
		}

		/// <summary>
		/// Set a header on this HttpResponseMessage (default), or its Content property if it's a known content-level header.
		/// No validation. Overwrites any existing value(s) for the header. 
		/// </summary>
		/// <param name="response">The HttpResponseMessage.</param>
		/// <param name="name">The header name.</param>
		/// <param name="value">The header value.</param>
		/// <param name="createContentIfNecessary">If it's a content-level header and there is no content, this determines whether to create an empty HttpContent or just ignore the header.</param>
		public static void SetHeader(this HttpResponseMessage response, string name, object value, bool createContentIfNecessary = true) {
			new HttpMessage(response).SetHeader(name, value, createContentIfNecessary);
		}

		// https://docs.microsoft.com/en-us/dotnet/api/system.net.http.headers.httpcontentheaders
		private static readonly string[] ContentLevelHeaderNames = {
			"allow", "content-disposition", "content-encoding", "content-language", "content-length",
			"content-location", "content-md5", "content-range", "content-type", "expires", "last-modified"
		};

		/// <summary>
		/// Returns true if the given header name belongs at content level rather than request/response level.
		/// </summary>
		internal static bool IsContentLevelHeader(string name) =>
			ContentLevelHeaderNames.Contains(name, StringComparer.OrdinalIgnoreCase);

		private static void SetHeader(this HttpMessage msg, string name, object value, bool createContentIfNecessary) {
			if (IsContentLevelHeader(name)) {
				// it's a content-level header
				if (msg.Content != null) {
					msg.Content.Headers.Remove(name);
				}
				else if (createContentIfNecessary && value != null) {
					msg.Content = new CapturedStringContent("");
					msg.Content.Headers.Clear();
				}
				else {
					return;
				}

				if (value != null)
					msg.Content.Headers.TryAddWithoutValidation(name, new[] { value.ToInvariantString() });
				return;
			}

			// it's a request/response-level header
			if (!name.OrdinalEquals("Set-Cookie", true)) // multiple set-cookie headers are allowed
				msg.Headers.Remove(name);
			if (value != null)
				msg.Headers.TryAddWithoutValidation(name, new[] { value.ToInvariantString() });
		}

		/// <summary>
		/// Wrapper class for treating HttpRequestMessage and HttpResponseMessage uniformly. (Unfortunately they don't have a common interface.)
		/// </summary>
		private class HttpMessage
		{
			private readonly HttpRequestMessage _request;
			private readonly HttpResponseMessage _response;

			public HttpHeaders Headers => _request?.Headers as HttpHeaders ?? _response?.Headers;

			public HttpContent Content {
				get => _request?.Content ?? _response?.Content;
				set {
					if (_request != null) _request.Content = value;
					else _response.Content = value;
				}
			}

			public HttpMessage(HttpRequestMessage request) {
				_request = request;
			}

			public HttpMessage(HttpResponseMessage response) {
				_response = response;
			}
		}
	}
}
