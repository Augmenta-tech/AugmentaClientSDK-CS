using System;
using System.Text.RegularExpressions;

namespace Augmenta
{
    /// <summary>
    /// An Augmenta software version. At the same major, minor, and patch,
    /// custom builds are ordered only against builds on the same channel.
    /// </summary>
    public class Version : IEquatable<Version>
    {
        private static readonly Regex versionPattern = new Regex(
            @"\A(?<major>[0-9]+)\.(?<minor>[0-9]+)\.(?<patch>[0-9]+)(?:(?<channel>[A-Za-z](?:[A-Za-z0-9_-]*[A-Za-z])?)(?<channelVersion>[0-9]+))?\z");

        public int Major { get; } = -1;
        public int Minor { get; } = -1;
        public int Patch { get; } = -1;
        public string Channel { get; } = string.Empty;
        public int ChannelVersion { get; } = -1;

        public bool IsValid => Major != -1;
        public bool IsBeta => Channel == "b";
        public bool IsRelease => Channel.Length == 0;
        public bool IsCustom => !IsBeta && !IsRelease;

        public Version()
        {
        }

        public Version(string version)
        {
            if (string.IsNullOrEmpty(version))
            {
                return;
            }

            var match = versionPattern.Match(version);
            if (!match.Success)
            {
                return;
            }

            Major = int.Parse(match.Groups["major"].Value);
            Minor = int.Parse(match.Groups["minor"].Value);
            Patch = int.Parse(match.Groups["patch"].Value);

            var channel = match.Groups["channel"];
            if (channel.Success)
            {
                Channel = channel.Value;
                ChannelVersion = int.Parse(match.Groups["channelVersion"].Value);
            }
        }

        public override string ToString()
        {
            var version = FormattableString.Invariant($"{Major}.{Minor}.{Patch}");
            return IsRelease ? version : version + Channel + ChannelVersion.ToString();
        }

        public bool Equals(Version other)
        {
            return other is object &&
                   Major == other.Major &&
                   Minor == other.Minor &&
                   Patch == other.Patch &&
                   Channel == other.Channel &&
                   ChannelVersion == other.ChannelVersion;
        }

        public override bool Equals(object obj) => Equals(obj as Version);

        public override int GetHashCode()
        {
            return HashCode.Combine(Major, Minor, Patch, Channel, ChannelVersion);
        }

        public static bool operator ==(Version left, Version right)
        {
            return ReferenceEquals(left, right) || (left is object && left.Equals(right));
        }

        public static bool operator !=(Version left, Version right) => !(left == right);

        public bool NewerThan(Version other)
        {
            if (other is null)
            {
                return false;
            }

            if (Major != other.Major)
            {
                return Major > other.Major;
            }

            if (Minor != other.Minor)
            {
                return Minor > other.Minor;
            }

            if (Patch != other.Patch)
            {
                return Patch > other.Patch;
            }

            return (IsRelease && other.IsBeta) ||
                   (Channel == other.Channel && ChannelVersion > other.ChannelVersion);
        }

        public bool OlderThan(Version other) => other?.NewerThan(this) == true;

        public bool EqualOrNewerThan(Version other) => NewerThan(other) || Equals(other);

        public bool EqualOrOlderThan(Version other) => OlderThan(other) || Equals(other);
    }
}
