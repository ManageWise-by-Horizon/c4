using Structurizr;

namespace c4_model_design
{
    public class LandscapeDiagram
    {
        private readonly C4 c4;

        // Actores
        public Person TeamLeader { get; private set; }
        public Person TeamMember { get; private set; }

        // Plataforma y sistemas externos
        public SoftwareSystem ScrumPlatform { get; private set; }
        public SoftwareSystem GoogleMeet { get; private set; }
        public SoftwareSystem Firebase { get; private set; }
        public SoftwareSystem GrokAI { get; private set; }
        public SoftwareSystem EmailProvider { get; private set; }

        public LandscapeDiagram(C4 c4)
        {
            this.c4 = c4;
        }

        public void Generate()
        {
            AddElements();
            AddRelationships();
            ApplyStyles();
            CreateView();
        }

        private void AddElements()
        {
            // Personas
            TeamLeader = c4.Model.AddPerson(
                "Team Leader",
                "Gestiona proyectos y equipos Scrum en la plataforma."
            );
            TeamLeader.AddTags("Person");

            TeamMember = c4.Model.AddPerson(
                "Team Member",
                "Colabora en tareas, actualiza avances y participa en ceremonias ágiles."
            );
            TeamMember.AddTags("Person");

            // Plataforma central
            ScrumPlatform = c4.Model.AddSoftwareSystem(
                "ManageWise",
                "Plataforma integral para gestión de proyectos ágiles con metodología Scrum."
            );
            ScrumPlatform.AddTags("Main Platform");

            // Sistemas externos
            GoogleMeet = c4.Model.AddSoftwareSystem("Google Meet", "Videoconferencias para ceremonias Scrum.");
            GoogleMeet.AddTags("External");

            Firebase = c4.Model.AddSoftwareSystem("Firebase Cloud Messaging", "Notificaciones push.");
            Firebase.AddTags("External");

            GrokAI = c4.Model.AddSoftwareSystem("Grok AI", "IA para generación de contenido y apoyo en decisiones.");
            GrokAI.AddTags("External");

            EmailProvider = c4.Model.AddSoftwareSystem("Email Provider", "Correos críticos (ej. alertas, recuperaciones).");
            EmailProvider.AddTags("External");
        }

        private void AddRelationships()
        {
            // Personas con la plataforma
            TeamLeader.Uses(ScrumPlatform, "Gestiona proyectos y supervisa al equipo.");
            TeamMember.Uses(ScrumPlatform, "Actualiza tareas y consulta backlog.");

            // Relaciones externas
            ScrumPlatform.Uses(GoogleMeet, "Integra videollamadas para ceremonias ágiles.");
            ScrumPlatform.Uses(Firebase, "Envía notificaciones push.");
            ScrumPlatform.Uses(GrokAI, "Usa IA para mejorar gestión y contenido.");
            ScrumPlatform.Uses(EmailProvider, "Envía notificaciones críticas.");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            styles.Add(new ElementStyle("Person") { Background = "#084c61", Color = "#ffffff", Shape = Shape.Person, FontSize = 22 });
            styles.Add(new ElementStyle("Main Platform") { Background = "#3C8243", Color = "#ffffff", Shape = Shape.RoundedBox });
            styles.Add(new ElementStyle("External") { Background = "#999999", Color = "#ffffff", Shape = Shape.RoundedBox });
        }

        private void CreateView()
        {
            var landscapeView = c4.ViewSet.CreateSystemLandscapeView(
                "Landscape",
                "Vista general del ecosistema de ManageWise."
            );

            landscapeView.AddAllSoftwareSystems();
            landscapeView.AddAllPeople();
        }
    }
}
