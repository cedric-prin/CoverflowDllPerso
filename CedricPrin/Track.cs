using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prin.Musique
{
    public class Track
    {

        #region Champs

        /// <summary>
        /// Identifiant de l'artiste.
        /// </summary>
        private string _id = "Inconnu";

        /// <summary>
        /// duré.
        /// </summary>
        private int _duration = 0;

        /// <summary>
        /// Lien de la page deezer de l'artiste.
        /// </summary>
        private string _link = "Inconnu";

        /// <summary>
        /// Titre de l'album.
        /// </summary>
        private string _title = "Inconnu";

        /// <summary>
        /// Titre de l'album.
        /// </summary>
        private string _preview = "Inconnu";

        private Artist _theArtist = new Artist();

        private Album _theAlbum = new Album();

        #region Propriétés

        public string id
        {
            get { return _id; }
            private set { _id = value; }
        }

        public int duration
        {
            get { return duration; }
            private set { _duration = value; }
        }

        public string link
        {
            get { return _link; }
            private set { _link = value; }
        }

        public string title
        {
            get { return _title; }
            private set { _title = value; }
        }

        public string preview
        {
            get { return _preview; }
            private set { _preview = value; }
        }

        public Artist theArtist
        {
            get { return _theArtist; }
            internal set { _theArtist = value; }
        }

        public Album theAlbum
        {
            get { return _theAlbum; }
            internal set { _theAlbum = value; }
        }

        #endregion

        #endregion

        #region Constructeurs

        /// <summary>
        /// Initialise une nouvelle instance par défaut de la classe Artist.
        /// Les propriétés de l'artiste ne peuvent pas être modifiées par la suite.
        /// </summary>
        public Track()
        {
        }

        /// <summary>
        /// Initialise une nouvelle instance par défaut de la classe Artist.
        /// Les propriétés de l'artiste ne peuvent pas être modifiées par la suite.
        /// </summary>
        /// <param name="id">Identifiant de l'artiste.</param>
        /// <param name="title">Titre de l'album.</param>
        public Track(string id, string title)
        {
            this.id = id;
            this.title = title;
        }

        /// <summary>
        /// Initialise une nouvelle instance de la classe Artist.
        /// </summary>
        /// <param name="id">Identifiant de l'artiste.</param>
        /// <param name="title">Titre de l'album.</param>
        /// <param name="link">Lien.</param>
        /// <param name="duration">Duré.</param>
        /// <param name="preview">Label de l'album.</param>
        /// <param name="theArtist">Artist.</param>
        /// <param name="theAlbum">Artist.</param>
        public Track(string id, string title, string link, int duration, string preview, Artist theArtist, Album theAlbum)
        {
            this.id = id;
            this.title = title;
            this.link = link;
            this.duration = duration;
            this.preview = preview;
            this.theArtist = theArtist;
            this.theAlbum = theAlbum;

        }

        #endregion

        #region Méthodes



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
