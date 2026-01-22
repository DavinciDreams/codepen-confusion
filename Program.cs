using System;
using System.Threading.Tasks;

namespace CodePenAgentFramework
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Create the CodePen agent
                        var codePenAgent = new CodePenWorkflowAgent();

                        // Build a minimal workflow with just the CodePen agent
                        var workflow = new WorkflowBuilder(codePenAgent).Build();

                        // Run the workflow with a CreatePenInput for 'Megawatts' with flame and particle effects
                        var input = new CreatePenInput
                        {
                                Html = @"<div class='megawatts-container'>
    <h1 class='megawatts-text'>Megawatts</h1>
    <canvas id='flame-canvas'></canvas>
</div>",
                                Css = @".megawatts-container {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    height: 100vh;
    background: #111;
}
.megawatts-text {
    font-size: 4rem;
    color: #fff;
    text-shadow: 0 0 40px #ff9800, 0 0 80px #ff5722;
    margin-bottom: 20px;
    font-family: 'Orbitron', sans-serif;
    letter-spacing: 0.1em;
}
#flame-canvas {
    width: 400px;
    height: 200px;
    background: transparent;
    display: block;
}",
                                Js = @"const canvas = document.getElementById('flame-canvas');
const ctx = canvas.getContext('2d');
canvas.width = 400;
canvas.height = 200;

const particles = [];
function randomBetween(a, b) { return a + Math.random() * (b - a); }

function createParticle() {
    const x = randomBetween(150, 250);
    const y = 180;
    const size = randomBetween(8, 18);
    const speedY = randomBetween(-2.5, -1.2);
    const speedX = randomBetween(-0.7, 0.7);
    const color = `rgba(${255},${randomBetween(80,180)},0,${randomBetween(0.2,0.7)})`;
    return { x, y, size, speedY, speedX, color, life: 0 };
}

function drawParticle(p) {
    ctx.beginPath();
    ctx.arc(p.x, p.y, p.size, 0, 2 * Math.PI);
    ctx.fillStyle = p.color;
    ctx.shadowColor = '#ff9800';
    ctx.shadowBlur = 20;
    ctx.fill();
}

function updateParticle(p) {
    p.x += p.speedX;
    p.y += p.speedY;
    p.size *= 0.97;
    p.life++;
}

function animate() {
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    if (particles.length < 120) {
        for (let i = 0; i < 4; i++) particles.push(createParticle());
    }
    for (let i = particles.length - 1; i >= 0; i--) {
        const p = particles[i];
        drawParticle(p);
        updateParticle(p);
        if (p.size < 1 || p.life > 60) particles.splice(i, 1);
    }
    requestAnimationFrame(animate);
}
animate();",
                                Editors = "111",
                                Title = "Megawatts Flame & Particles",
                                Description = "Megawatts with animated flame and particle effects."
                        };

                        // Run the agent directly (simulate workflow execution)
                        var result = await codePenAgent.RunAsync(
                                new AgentRequest(input),
                                new AgentContext("test"));
                        Console.WriteLine($"CodePen result: {result.Output}");
        }
    }
}
