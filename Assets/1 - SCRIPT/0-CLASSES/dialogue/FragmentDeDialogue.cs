using UnityEngine;
using System.Collections.Generic;
using YKW.Core.Item.Enum;

[System.Serializable]
public class FragmentDeDialogue{
    public int auteurConditionnelle;
    public int IdÉlément;
    public TypeDialogue type;
    public string phrase;
    public QuiJeSuis quiJeSuis;
    public string nom;
    [Min(1)]public int quantitée = 1;//si ces un cadeau, il y a une quantitée
    public CatégorieItem typeObjet;
    [Header("Opération")]
    public List<Conditionnelle> conditionnelle = new List<Conditionnelle>();
    public bool cesUneExclamation;
    public List<int> listeProduitBoutique = new List<int>();
    public CatégorieQuête categorieQuete;
    public bool endQuest;
    public QuestMenuInformation infoQuest = new QuestMenuInformation();

    public bool variableAActivée;
    public string imagePath;
    public string imageDePresentationPath;
    [System.NonSerialized] private Sprite _imageRuntime;
    [System.NonSerialized] private Sprite _imageDePresentationRuntime;
    public bool ilDevientNotreAmi = true;
    public string surnomYoKai = "";
    public bool donnerTousPvPourTousLesYoKai = true;
    public int combienDePv = 0;
    [Min(0)] public int idYokai1 = 0;
    [Range(1,99)] public int niveauYokai1 = 10;
    [Min(0)] public int idYokai2 = 0;
    [Range(1,99)] public int niveauYokai2 = 10;
    [Min(0)] public int idYokai3 = 0;
    [Range(1,99)] public int niveauYokai3 = 10;

    public Sprite image {
        get {
            if (_imageRuntime != null) return _imageRuntime;
            if (string.IsNullOrEmpty(imagePath)) return null;
            return Resources.Load<Sprite>(imagePath);
        }
        set {
            _imageRuntime = value;
        }
    }

    public Sprite imageDePrésentation {
        get {
            if (_imageDePresentationRuntime != null) return _imageDePresentationRuntime;
            if (string.IsNullOrEmpty(imageDePresentationPath)) return null;
            return Resources.Load<Sprite>(imageDePresentationPath);
        }
        set {
            _imageDePresentationRuntime = value;
        }
    }
}

