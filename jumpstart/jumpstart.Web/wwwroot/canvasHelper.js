window.startCamera = async (videoId) => {
    const video = document.getElementById(videoId);
    try {
        const stream = await navigator.mediaDevices.getUserMedia({ video: true });
        video.srcObject = stream;
        video.play();
    } catch (err) {
        console.error("Error accessing camera: ", err);
    }
};

window.stopCamera = (videoId) => {
    const video = document.getElementById(videoId);
    const stream = video.srcObject;
    if (stream) {
        const tracks = stream.getTracks();
        tracks.forEach(track => track.stop());
        video.srcObject = null;
    }
};

window.captureToCanvas = (canvasContainerId, videoId) => {
    const video = document.getElementById(videoId);
    const canvas = document.querySelector(`#${canvasContainerId} canvas`);
    if (video && canvas) {
        const context = canvas.getContext('2d');
        context.drawImage(video, 0, 0, canvas.width, canvas.height);
    }
};

window.resetCamera = (videoId) => {
    window.stopCamera(videoId);
};

window.downloadCanvas = (canvasContainerId, fileName) => {
    const canvas = document.querySelector(`#${canvasContainerId} canvas`);
    if (canvas) {
        const link = document.createElement('a');
        link.download = fileName;
        link.href = canvas.toDataURL();
        link.click();
    }
};
