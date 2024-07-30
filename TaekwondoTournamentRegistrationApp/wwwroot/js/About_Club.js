 const lenis = new Lenis({
    duration: 1.20,
    easing: (t) => Math.min(1, 1.001 - Math.pow(2, -10 * t)), 
    direction: 'vertical',
    gestureDirection: 'vertical', 
    smooth: true,
    mouseMultiplier: 1,
    smoothWheel:true,
  })


const splitCharTypes = document.querySelectorAll('.SplitCharEntry');

splitCharTypes.forEach((char, i) => {

const SplitCharEntryText = new SplitType(char, { types: 'chars' });

    gsap.from(SplitCharEntryText.chars, {
scrollTrigger:
{
trigger: char,
start: 'top 80%',
            end: 'top 20%',
            scrub: false,
            markers: false,
        },
        opacity: 0,
        stagger: 0.12,
        delay:0.6,
        scale: 1.4,
        duration:1,
        ease:'power3'
    })
});

const splitWordTypes = document.querySelectorAll('.SplitWordEntry')

splitWordTypes.forEach((word, i) => {

const SplitWordEntryText = new SplitType(word, { types: 'words' })

    gsap.from(SplitWordEntryText.words, {
    scrollTrigger:
    {
    trigger: word,
    start: 'top 80%',
                end: 'top 20%',
                scrub: false,
                markers: false,
            },
            y: -30 + (-10*i),
            opacity: 0,
            stagger: 0.2,
            duration:1,
            ease:'power3'
        })
});

const splitWordFadeIns= document.querySelectorAll('.SplitWordFadeIn')

splitWordFadeIns.forEach((word, i) => {

const SplitWordEntryText = new SplitType(word, { types: 'words' })

    gsap.from(SplitWordEntryText.words, {
    scrollTrigger:
    {
    trigger: word,
    start: 'top 80%',
                end: 'top 20%',
                scrub: false,
                markers: false,
            },
            opacity: 0,
            stagger: 0.1,
            duration:0.3,
            ease:'power1'
        })
});

const FadeInLefts = document.querySelectorAll('.FadeInLeft')

FadeInLefts.forEach((object, i) => {

    gsap.from(object, {
    scrollTrigger:
    {
        trigger: object,
        start: 'top 80%',
        end: 'top 20%',
        scrub: true,
        markers: false,
    },
        x: -50,
        opacity: 0,
        stagger: 3 * i,
        duration:1,
        ease:'power3',
        delay:2*i,
    })
});

const FadeInRights = document.querySelectorAll('.FadeInRight')

FadeInRights.forEach((object, i) => {

    gsap.from(object, {
    scrollTrigger:
    {
        trigger: object,
        start: 'top 80%',
        end: 'top 20%',
        scrub: true,
        markers: false,
    },
        x: 50,
        opacity: 0,
        stagger: 3 * i,
        duration:1,
        ease:'power3',
        delay:2*i,
    })
});

const ArriveCenteredScales = document.querySelectorAll('.ArriveCenteredScale')

ArriveCenteredScales.forEach((object, i) => {

    gsap.from(object, {
    scrollTrigger:
    {
        trigger: object,
        start: 'top 90%',
        end: 'top 30%',
        scrub: true,
        markers: false,
    },
        scale:0,
        opacity: 0,
        stagger: 3 * i,
        duration:3,
        ease:'elastic.out',
    })
});

const ArriveCenteredScalesSimple = document.querySelectorAll('.ArriveCenteredScaleSimple')

ArriveCenteredScalesSimple.forEach((object, i) => {

    gsap.from(object, {
    scrollTrigger:
    {
        trigger: object,
        start: 'top 90%',
        end: 'top 70%',
        scrub: true,
        markers: false,
    },
        scale:0,
        opacity: 0,
        stagger: 3 * i,
        duration:3,
        ease:'elastic.In',
    })
});


 var tl = gsap.timeline({
      scrollTrigger: {
        trigger: ".ClubInfoShort",
        scrub: true,
        pin: false,
        start: "top +70%",
        end: "top +40%",
        markers:true
      },
    });

    let icons = [document.querySelectorAll(".ArriveLeftStagger")];
    
    icons.forEach((iconSelector, index) =>{
      tl.from(iconSelector, {
        opacity: 0,
        ease: 'power1.out',
        scale:0.5,
        duration: 8,
        translateX:'-50px',
        rotate:'-25deg',
        stagger:{amount:10},
      }, 4*index);
    })

    // Fix mobile version
ScrollTrigger.observe({
trigger: 'body',
    type: "touch,pointer", // comma-delimited list of what to listen for ("wheel,touch,scroll,pointer")
    onUp: () => { ScrollTrigger.update(); },
});

lenis.on('scroll', ScrollTrigger.update)

gsap.ticker.add((time)=>{
  lenis.raf(time * 1000)
})

gsap.ticker.lagSmoothing(0)

function raf(time) {
    lenis.raf(time)
    requestAnimationFrame(raf)
}
  requestAnimationFrame(raf)


