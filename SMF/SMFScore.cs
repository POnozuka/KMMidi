using System.Collections.Generic;

namespace KM.Midi
{
    /// <summary>
    /// SMFScore has a SMFTrack(SetupTrack) and few SMFTracks(PartTracks).
    /// </summary>
    public class SMFScore
    {
        public StandardMidiFile Parent { get; private set; }

        public SMFTrack? SetupTrack { get; private set; } = null;
        public List<SMFTrack> PartTracks { get; private set; } = new List<SMFTrack>();
        public int Port { get; internal set; } = int.MinValue;

        public SMFTrack ConductorTrack => Parent.ConductorTrack;

        public SMFScore(StandardMidiFile parent)
        {
            Parent = parent;
        }

        public void AddTrack(SMFTrack track)
        {
            if (Port == int.MinValue)
                Port = track.Port;
            if (Port != track.Port)
                return;

            if (track.TrackType == SMFTrackType.ScoreSetup)
                SetupTrack = track;
            else
                PartTracks.Add(track);
        }
    }
}