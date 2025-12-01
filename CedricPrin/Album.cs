using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Prin.Musique
{
    public class Album
    {

        #region Champs

        /// <summary>
        /// Identifiant de l'artiste.
        /// </summary>
        private string _id = "Inconnu";

        /// <summary>
        /// Titre de l'album.
        /// </summary>
        private string _title = "Inconnu";

        /// <summary>
        /// Lien de la page deezer de l'artiste.
        /// </summary>
        private string _link = "Inconnu";

        /// <summary>
        /// Cover de l'album.
        /// </summary>
        private string _cover = "Inconnu";

        /// <summary>
        /// duré.
        /// </summary>
        private int _duration = 0;

        /// <summary>
        /// label de l'album.
        /// </summary>
        private string _label = "Inconnu";

        /// <summary>
        /// Date.
        /// </summary>
        private DateTime _releaseDate;

        /// <summary>
        /// nombre de fans.
        /// </summary>
        private int _nbFans = 0;

        /// <summary>
        /// nombre de fans.
        /// </summary>
        private int _nbTracks = 0;

        /// <summary>
        /// Liste des albums de l'artiste.
        /// </summary>
        private List<Track> _lesTracks = new List<Track>();

        private Artist _theArtist = new Artist();

        #region Propriétés

        public string id
        {
            get { return _id; }
            private set { _id = value; }
        }

        public string title
        {
            get { return _title; }
            private set { _title = value; }
        }

        public string link
        {
            get { return _link; }
            private set { _link = value; }
        }

        public string cover
        {
            get { return _cover; }
            private set { _cover = value; }
        }

        public int duration
        {
            get { return _duration; }
            private set { _duration = value; }
        }

        public string label
        {
            get { return _label; }
            private set { _label = value; }
        }

        public DateTime releaseDate
        {
            get { return _releaseDate; }
            private set { _releaseDate = value; }
        }

        public int nbFans
        {
            get { return _nbFans; }
            private set { _nbFans = value; }
        }

        public int nbTracks
        {
            get { return _nbTracks; }
            private set { _nbTracks = value; }
        }

        public List<Track> lesTracks
        {
            get { return _lesTracks; }
            internal set { _lesTracks = value; }
        }

        public Artist theArtist
        {
            get { return _theArtist; }
            internal set { _theArtist = value; }
        }

        #endregion

        #endregion

        #region Constructeurs

        /// <summary>
        /// Initialise une nouvelle instance par défaut de la classe Artist.
        /// Les propriétés de l'artiste ne peuvent pas être modifiées par la suite.
        /// </summary>
        public Album()
        {
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe Artist.
        /// </summary>
        /// <param name="id">Identifiant de l'artiste</param>
        /// <param name="title">Titre de l'album.</param>

        public Album(string id, string title)
        {
            this.id = id;
            this.title = title;

        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe Artist.
        /// </summary>
        /// <param name="id">Identifiant de l'artiste</param>
        /// <param name="title">Titre de l'album.</param>
        /// <param name="cover">Cover de l'album.</param>

        public Album(string id, string title, string cover)
        {
            this.id = id;
            this.title = title;
            this.cover = cover;

        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe Artist.
        /// </summary>
        /// <param name="id">Identifiant de l'artiste</param>
        /// <param name="title">Titre de l'album.</param>
        /// <param name="cover">Cover de l'album.</param>
        /// <param name="theArtist">Artist.</param>

        public Album(string id, string title, string cover, Artist theArtist)
        {
            this.id = id;
            this.title = title;
            this.cover = cover;
            this.theArtist = theArtist;

        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe Artist.
        /// </summary>
        /// <param name="id">Identifiant de l'artiste.</param>
        /// <param name="title">Titre de l'album.</param>
        /// <param name="link">Lien.</param>
        /// <param name="cover">Cover de l'album.</param>
        /// <param name="duration">Duré.</param>
        /// <param name="label">Label de l'album.</param>
        /// <param name="nbFans">Nombre de fans de l'artiste.</param>
        /// <param name="releaseDate">Date.</param>
        /// <param name="theArtist">Artist.</param>
        public Album(string id, string title, string link, string cover, int duration, string label, int nbFans, DateTime releaseDate, Artist theArtist)
        {
            this.id = id;
            this.title = title;
            this.link = link;
            this.cover = cover;
            this.duration = duration;
            this.label = label;
            this.nbFans = nbFans;
            this.releaseDate = releaseDate;
            this.theArtist = theArtist;

        }

        #endregion

        #region Méthodes

        /// <summary>
        /// Ajoute un album à la liste des albums de l'artiste.
        /// </summary>
        /// <param name="unTrack">Album à ajouter à la liste.</param>
        public void addTrack(Track unTrack)
        {
            if (lesTracks == null)
                lesTracks = new List<Track>();
            lesTracks.Add(unTrack);

            unTrack.theAlbum = this;
            unTrack.theArtist = this.theArtist;
            nbTracks++;

            unTrack.theAlbum = this;
            unTrack.theArtist = this.theArtist;

        }

        /// <summary>
        /// Obtient une copie de la liste des albums de l'artiste.  Null si la liste des albums n'est pas connue.
        /// </summary>
        public List<Track> getLesTracks()
        {
            return lesTracks;

        }

        #endregion

        #region Méthodes redéfinies

        /// <summary>
        /// Obtient le nom de l'artiste.
        /// </summary>
        /// <returns>Nom de l'artiste.</returns>
        public override string ToString()
        {
            return title;
        }

        #endregion

    }
}
