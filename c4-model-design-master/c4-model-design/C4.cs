using System;
using Structurizr;
using Structurizr.Api;

namespace c4_model_design
{
    public class C4
    {
        private readonly long workspaceId = 106497;
        private readonly string apiKey = "3d3aba41-e0e3-4d94-8f02-eccacbcaf634";
        private readonly string apiSecret = "02b8f996-b306-4ffe-afa0-c10f63a362fc";

        public StructurizrClient StructurizrClient { get; }
        public Workspace Workspace { get; }
        public Model Model { get; }
        public ViewSet ViewSet { get; }

        public C4()
        {
            string workspaceName = "ManageWise";
            string workspaceDescription = "C4 Model for Agile Project Management Platform - Centralized + AI Database Architecture";
            StructurizrClient = new StructurizrClient(apiKey, apiSecret);
            Workspace = new Workspace(workspaceName, workspaceDescription);
            Model = Workspace.Model;
            ViewSet = Workspace.Views;
        }

        public void Generate()
        {
            // Crear diagramas
            LandscapeDiagram landscapeDiagram = new LandscapeDiagram(this);
            ContextDiagram contextDiagram = new ContextDiagram(this);
            ContainerDiagram containerDiagram = new ContainerDiagram(this);
            IAMComponentsDiagram iamComponentsDiagram = new IAMComponentsDiagram(this);
            ProfileComponents profileComponents = new ProfileComponents(this);
            SubscriptionComponents subscriptionComponents = new SubscriptionComponents(this);
            ProjectComponents projectComponents = new ProjectComponents(this);
            NotificationComponentsDiagram notificationComponentsDiagram = new NotificationComponentsDiagram(this);
            AIComponentsDiagram aiComponentsDiagram = new AIComponentsDiagram(this);
            ScrumArtifactsComponentsDiagram scrumArtifactsComponentsDiagram = new ScrumArtifactsComponentsDiagram(this);
            DeploymentDiagram deploymentDiagram = new DeploymentDiagram(this);



            // Generar diagramas
            landscapeDiagram.Generate();
            contextDiagram.Generate();
            containerDiagram.Generate();
            iamComponentsDiagram.Generate();
            profileComponents.Generate();
            subscriptionComponents.Generate();
            projectComponents.Generate();
            notificationComponentsDiagram.Generate();
            aiComponentsDiagram.Generate();
            scrumArtifactsComponentsDiagram.Generate();
            deploymentDiagram.Generate();

            // Subir el espacio de trabajo a Structurizr
            StructurizrClient.PutWorkspace(workspaceId, Workspace);

        }
    }
}
