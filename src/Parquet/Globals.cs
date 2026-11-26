namespace Parquet;

/// <summary>
/// Global values.
/// In upstream, CI runs envsubst to put actual values inside it; in this fork they are written in directly. Prefer global constants to reflection as reflection is not
/// available everywhere.
/// </summary>
public static class Globals {

    /// <summary>
    /// Library version
    /// </summary>
    public static readonly string Version = "6.1.0-parqueter.1";

    /// <summary>
    /// Github Actions stamped commit SHA. For more supported variables see
    /// https://docs.github.com/en/actions/learn-github-actions/variables
    /// </summary>
    public static readonly string GithubSha = "c179d97bd2549b5f44a9241e729f869d4947ee59";
}
